using System.Net;

namespace TraktNET
{
    internal static partial class RequestHandler
    {
        internal static string CreateAuthorizationUrl(TraktContext context, string clientID, string redirectUri,
            string? state = null, bool? showSignupPage = null, bool? forceLoginPrompt = null,
            string? codeChallenge = null, string? codeChallengeMethod = null)
        {
            ValidateAuthorizationUrlArguments(clientID, redirectUri, state, codeChallenge, codeChallengeMethod);
            return BuildAuthorizationUrl(context, clientID, redirectUri, state, showSignupPage, forceLoginPrompt, codeChallenge, codeChallengeMethod);
        }

        internal static async Task<TraktResponse<TraktDevice>> GetDeviceAsync(TraktContext context, DeviceRequest request,
            CancellationToken cancellationToken = default)
        {
            TraktResponse<TraktDevice> response = await ExecuteSingleItemRequestAsync<TraktDevice>(context, request, cancellationToken).ConfigureAwait(false);
            context.Device = response.Content;

            return response;
        }

        internal static async Task<TraktResponse<TraktAuthorization>> GetAuthorizationAsync(TraktContext context,
            AuthorizationRequest request, CancellationToken cancellationToken = default)
        {
            TraktResponse<TraktAuthorization> response = await ExecuteSingleItemRequestAsync<TraktAuthorization>(context, request, cancellationToken).ConfigureAwait(false);
            context.Authorization = response.Content;

            // The PKCE code verifier is single-use, so it must not be reused for later exchanges.
            if (request.TraktAuthorizationPost.CodeVerifier != null)
                context.CodeVerifier = null;

            return response;
        }

        internal static async Task<TraktResponse<TraktAuthorization>> RefreshAuthorizationAsync(TraktContext context,
            AuthorizationRefreshRequest request, CancellationToken cancellationToken = default)
        {
            TraktResponse<TraktAuthorization> response = await ExecuteSingleItemRequestAsync<TraktAuthorization>(context, request, cancellationToken).ConfigureAwait(false);
            context.Authorization = response.Content;

            return response;
        }

        internal static async Task<TraktResponse> RevokeAuthorizationAsync(TraktContext context,
            AuthorizationRevokeRequest request, CancellationToken cancellationToken = default)
        {
            TraktResponse response = await ExecuteNoContentRequestAsync(context, request, cancellationToken).ConfigureAwait(false);
            context.Authorization = TraktAuthorization.CreateWith(string.Empty, string.Empty);

            return response;
        }

        internal static async Task<TraktResponse<TraktAuthorization>> PollForAuthorizationAsync(TraktContext context,
            AuthorizationPollRequest request, TraktDevice device, CancellationToken cancellationToken = default)
        {
            request.Validate();

            var interval = TimeSpan.FromSeconds(device.IntervalInSeconds);

            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();

                using var pollRequest = new AuthorizationPollRequest
                {
                    TraktAuthorizationPollPost = request.TraktAuthorizationPollPost,
                    Flags = request.Flags
                };

                ExceptionParameters pendingParameters;

                // The response is released before waiting for the next poll.
                using (RequestResponse response = await ExecutePollingRequestAsync(context, pollRequest, cancellationToken).ConfigureAwait(false))
                {
                    if (response.ResponseMessage.StatusCode == HttpStatusCode.OK && response is ContentRequestResponse contentResponse
                        && contentResponse.ResponseContentStream != Stream.Null)
                    {
                        TraktAuthorization? authorization = await contentResponse.ResponseContentStream.ReadAsJsonAsync<TraktAuthorization>(cancellationToken).ConfigureAwait(false);

                        if (authorization != null)
                        {
                            context.Authorization = authorization;

                            // The authorization was read from the content, so the response has one.
                            return TraktResponse<TraktAuthorization>.Create(
                                response.ResponseMessage.StatusCode, authorization, response.TraktHeaders,
                                response.ResponseMessage.Headers, response.ResponseMessage.Content!.Headers);
                        }
                    }

                    if (response is not PendingPollingResponse pendingResponse)
                    {
                        // Unsuccessful status codes are already handled while executing the request, so only successful responses
                        // without an authorization remain here (another status code than 200, or no content).
                        throw new TraktApiAuthenticationDeviceException("Device authorization polling failed - unexpected response",
                            await ExceptionParameters.CreateAsync(pollRequest, response.ResponseMessage, response.TraktHeaders, true, cancellationToken).ConfigureAwait(false));
                    }

                    pendingParameters = pendingResponse.Parameters;
                }

                // The device code expires by the clock: the requests take time too, so the sum of the intervals is not enough. If it
                // expires before the next poll, the polling times out now instead of waiting for it.
                if (device.CreatedAt.AddSeconds(device.ExpiresInSeconds) - DateTime.UtcNow <= interval)
                    throw new TraktApiAuthenticationDeviceException("Device authorization polling timed out.", pendingParameters);

                await Task.Delay(interval, cancellationToken).ConfigureAwait(false);
            }
        }

        private static async Task<RequestResponse> ExecutePollingRequestAsync(TraktContext context, RequestBase request,
            CancellationToken cancellationToken = default)
        {
            // The post was validated before the first poll. It is not validated again, as the device code can expire between the
            // polls: then the polling times out, or Trakt answers 410 (a TraktApiAuthenticationDeviceException), not a validation exception.
            request.BuildUri();
            AddRequestMessageHeaders(context, request);

            HttpClient httpClient = context.GetHttpClient(request.Flags.IsAuthorizationRequest);

            HttpResponseMessage responseMessage = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead,
                    cancellationToken).ConfigureAwait(false);

            try
            {
                TraktResponseHeaders traktHeaders = await ParseTraktResponseHeadersAsync(responseMessage.Headers, cancellationToken).ConfigureAwait(false);

                if (!responseMessage.IsSuccessStatusCode)
                {
                    // A bad request response means that the authorization is still pending: the normal shape of the polling loop.
                    if (responseMessage.StatusCode == HttpStatusCode.BadRequest)
                    {
                        return new PendingPollingResponse
                        {
                            ResponseMessage = responseMessage,
                            TraktHeaders = traktHeaders,
                            Parameters = await ExceptionParameters.CreateAsync(request, responseMessage, traktHeaders, true, cancellationToken).ConfigureAwait(false)
                        };
                    }

                    await HandleErrorAsync(request, responseMessage, traktHeaders, true, cancellationToken).ConfigureAwait(false);
                }

                Stream responseContentStream = Stream.Null;

                // A response without content has no content (.NET Framework) or an empty one (.NET 5 and later), which isn't read.
                // The small content of the token is buffered: its length is known also without a Content-Length (chunked), and it
                // can be read again for the exception of a response without an authorization (e.g. "null").
                if (responseMessage.StatusCode != HttpStatusCode.NoContent && responseMessage.Content != null)
                {
#if NET9_0_OR_GREATER
                    await responseMessage.Content.LoadIntoBufferAsync(cancellationToken).ConfigureAwait(false);
#else
                    await responseMessage.Content.LoadIntoBufferAsync().ConfigureAwait(false);
#endif

                    if (responseMessage.Content.Headers.ContentLength != 0)
                    {
#if NET5_0_OR_GREATER
                        responseContentStream = await GetResponseContentStreamAsync(responseMessage, cancellationToken).ConfigureAwait(false);
#else
                        responseContentStream = await GetResponseContentStreamAsync(responseMessage).ConfigureAwait(false);
#endif
                    }
                }

                return new ContentRequestResponse
                {
                    ResponseMessage = responseMessage,
                    ResponseContentStream = responseContentStream,
                    TraktHeaders = traktHeaders
                };
            }
            catch
            {
                responseMessage.Dispose();
                throw;
            }
        }
        private static string CreateEncodedAuthorizationUriParameters(string clientID, string redirectUri, string? state = null,
            bool? showSignupPage = null, bool? forceLoginPrompt = null, string? codeChallenge = null, string? codeChallengeMethod = null)
        {
            var uriParams = new Dictionary<string, string>
            {
                ["response_type"] = "code",
                ["client_id"] = clientID,
                ["redirect_uri"] = redirectUri
            };

            if (!string.IsNullOrEmpty(state))
                uriParams["state"] = state!;

            if (showSignupPage.HasValue)
                uriParams.Add("signup", showSignupPage.Value.ToString().ToLowerInvariant());

            if (forceLoginPrompt.HasValue && forceLoginPrompt.Value)
                uriParams.Add("prompt", "login");

            if (!string.IsNullOrEmpty(codeChallenge))
            {
                uriParams.Add("code_challenge", codeChallenge!);
                uriParams.Add("code_challenge_method", !string.IsNullOrEmpty(codeChallengeMethod) ? codeChallengeMethod! : "S256");
            }

            IEnumerable<string> encodedParams = uriParams.Select(kvp => $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value)}");
            string encodedUri = string.Join("&", encodedParams);

            return $"?{encodedUri}";
        }

        private static string BuildAuthorizationUrl(TraktContext context, string clientID, string redirectUri, string? state = null,
            bool? showSignupPage = null, bool? forceLoginPrompt = null, string? codeChallenge = null, string? codeChallengeMethod = null)
        {
            string encodedUriParams = CreateEncodedAuthorizationUriParameters(clientID, redirectUri, state, showSignupPage, forceLoginPrompt, codeChallenge, codeChallengeMethod);
            return $"{context.BaseAuthorizationUri}oauth/authorize{encodedUriParams}";
        }

        private static void ValidateAuthorizationUrlArguments(string clientID, string redirectUri)
        {
            if (string.IsNullOrEmpty(clientID) || clientID.ContainsWhiteSpace())
                throw new ArgumentException("client id not valid", nameof(clientID));

            if (string.IsNullOrEmpty(redirectUri) || redirectUri.ContainsWhiteSpace())
                throw new ArgumentException("redirect uri not valid", nameof(redirectUri));
        }

        private static void ValidateAuthorizationUrlArguments(string clientID, string redirectUri, string? state,
            string? codeChallenge = null, string? codeChallengeMethod = null)
        {
            ValidateAuthorizationUrlArguments(clientID, redirectUri);

            if (state != null && (state.Length == 0 || state.ContainsWhiteSpace()))
                throw new ArgumentException("state not valid", nameof(state));

            if (codeChallenge != null && (codeChallenge.Length == 0 || codeChallenge.ContainsWhiteSpace()))
                throw new ArgumentException("code challenge not valid", nameof(codeChallenge));

            if (codeChallengeMethod != null && (codeChallengeMethod.Length == 0 || codeChallengeMethod.ContainsWhiteSpace()))
                throw new ArgumentException("code challenge method not valid", nameof(codeChallengeMethod));

            if (codeChallenge == null && codeChallengeMethod != null)
                throw new ArgumentException("code challenge method cannot be set without code challenge", nameof(codeChallengeMethod));
        }
    }

    internal record class PendingPollingResponse : RequestResponse
    {
        internal required ExceptionParameters Parameters { get; init; }
    }
}
