using System.Net;
using System.Net.Http.Headers;

namespace TraktNET
{
    internal static partial class RequestHandler
    {
        internal static async Task<TraktResponse> ExecuteNoContentRequestAsync(TraktContext context, RequestBase request,
            CancellationToken cancellationToken = default)
        {
            using RequestResponse response = await ExecuteRequestAsync(false, context, request, cancellationToken).ConfigureAwait(false);
            return TraktResponse.Create(response.ResponseMessage.StatusCode, response.TraktHeaders, response.ResponseMessage.Headers);
        }

        internal static async Task<TraktResponse<TResponseContentType>> ExecuteSingleItemRequestAsync<TResponseContentType>(
            TraktContext context, RequestBase request, CancellationToken cancellationToken = default)
            where TResponseContentType : class
        {
            using var response = (ContentRequestResponse)await ExecuteRequestAsync(true, context, request, cancellationToken).ConfigureAwait(false);

            TResponseContentType? responseContent = null;

            if (response.ResponseMessage.StatusCode != HttpStatusCode.NoContent)
            {
                responseContent =
                    await response.ResponseContentStream.ReadAsJsonAsync<TResponseContentType>(cancellationToken).ConfigureAwait(false);
            }

            return TraktResponse<TResponseContentType>.Create(response.ResponseMessage.StatusCode, responseContent,
                response.TraktHeaders, response.ResponseMessage.Headers, response.ResponseMessage.Content?.Headers);
        }

        internal static async Task<TraktListResponse<TResponseContentType>> ExecuteListRequestAsync<TResponseContentType>(
            TraktContext context, RequestBase request, CancellationToken cancellationToken = default)
        {
            using var response = (ContentRequestResponse)await ExecuteRequestAsync(true, context, request, cancellationToken).ConfigureAwait(false);

            IReadOnlyList<TResponseContentType>? responseContent = null;

            if (response.ResponseMessage.StatusCode != HttpStatusCode.NoContent)
            {
                responseContent =
                    await response.ResponseContentStream.ReadAsJsonArrayAsync<TResponseContentType>(cancellationToken).ConfigureAwait(false);
            }

            return TraktListResponse<TResponseContentType>.Create(response.ResponseMessage.StatusCode, responseContent,
                response.TraktHeaders, response.ResponseMessage.Headers, response.ResponseMessage.Content?.Headers);
        }

        internal static async Task<TraktPagedResponse<TResponseContentType>> ExecutePagedListRequestAsync<TResponseContentType>(
            TraktContext context, RequestBase request, Func<uint?, uint?, RequestBase>? requestBuilder, CancellationToken cancellationToken = default)
        {
            using var response = (ContentRequestResponse)await ExecuteRequestAsync(true, context, request, cancellationToken).ConfigureAwait(false);

            IReadOnlyList<TResponseContentType>? responseContent = null;

            if (response.ResponseMessage.StatusCode != HttpStatusCode.NoContent)
            {
                responseContent =
                    await response.ResponseContentStream.ReadAsJsonArrayAsync<TResponseContentType>(cancellationToken).ConfigureAwait(false);
            }

            var pagedResponse = TraktPagedResponse<TResponseContentType>.Create(response.ResponseMessage.StatusCode, responseContent,
                response.TraktHeaders, response.ResponseMessage.Headers, response.ResponseMessage.Content?.Headers);

            pagedResponse.Context = context;
            pagedResponse.RequestBuilder = requestBuilder;

            return pagedResponse;
        }

        private static Task<RequestResponse> ExecuteRequestAsync(bool withContent, TraktContext context, RequestBase request,
            CancellationToken cancellationToken = default)
            => DisposeRequestAfterAsync(request, SendRequestAsync(withContent, context, request, cancellationToken));

        /// <summary>
        /// Awaits the execution of <paramref name="request" /> and then disposes it, with its content, as nothing reads it afterwards.
        /// <para>
        /// A <see cref="TraktApiException" /> exposes the request as <see cref="TraktApiException.RequestMessage" />, so the request is
        /// kept, when the execution throws one: it is then collected together with the exception.
        /// </para>
        /// </summary>
        private static async Task<RequestResponse> DisposeRequestAfterAsync(RequestBase request, Task<RequestResponse> execution)
        {
            try
            {
                RequestResponse response = await execution.ConfigureAwait(false);
                request.Dispose();
                return response;
            }
            catch (Exception exception) when (exception is not TraktApiException)
            {
                request.Dispose();
                throw;
            }
        }

        private static async Task<RequestResponse> SendRequestAsync(bool withContent, TraktContext context, RequestBase request,
            CancellationToken cancellationToken = default)
        {
            request.Validate();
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
                    await HandleErrorAsync(request, responseMessage, traktHeaders, false, cancellationToken).ConfigureAwait(false);
                }

                if (withContent)
                {
                    Stream responseContentStream = Stream.Null;

                    if (responseMessage.StatusCode != HttpStatusCode.NoContent && responseMessage.Content != null)
                    {
#if NET5_0_OR_GREATER
                        responseContentStream = await GetResponseContentStreamAsync(responseMessage, cancellationToken).ConfigureAwait(false);
#else
                        responseContentStream = await GetResponseContentStreamAsync(responseMessage).ConfigureAwait(false);
#endif
                    }

                    return new ContentRequestResponse
                    {
                        ResponseMessage = responseMessage,
                        ResponseContentStream = responseContentStream,
                        TraktHeaders = traktHeaders
                    };
                }

                return new RequestResponse
                {
                    ResponseMessage = responseMessage,
                    TraktHeaders = traktHeaders
                };
            }
            catch
            {
                responseMessage.Dispose();
                throw;
            }
        }

        private static void AddRequestMessageHeaders(TraktContext context, RequestBase request)
        {
            const string AuthenticationScheme = "Bearer";

            request.Headers.Add(Constants.Request.Headers.APIVersionHeaderKey, $"{Constants.Api.Version}");
            request.Headers.Add(Constants.Request.Headers.APIClientIDHeaderKey, context.ClientID);

            if (!string.IsNullOrWhiteSpace(context.UserAgent))
            {
                request.Headers.UserAgent.ParseAdd(context.UserAgent);
            }

            TraktOAuthRequirement oauthRequirement = request.OAuthRequirement;

            if (oauthRequirement == TraktOAuthRequirement.NotRequired)
            {
                return;
            }

            if (context.IgnoreOAuthIfOptional && (oauthRequirement == TraktOAuthRequirement.Optional
                || oauthRequirement == TraktOAuthRequirement.OptionalButMightBeRequired))
            {
                return;
            }

            if (context.Authorization is { IsValid: true } authorization)
            {
                request.Headers.Authorization = new AuthenticationHeaderValue(AuthenticationScheme, authorization.AccessToken);
            }
        }

#if NET5_0_OR_GREATER
        private static Task<Stream> GetResponseContentStreamAsync(HttpResponseMessage responseMessage, CancellationToken cancellationToken = default)
            => responseMessage.Content.ReadAsStreamAsync(cancellationToken);
#else
        private static Task<Stream> GetResponseContentStreamAsync(HttpResponseMessage responseMessage)
            => responseMessage.Content.ReadAsStreamAsync();
#endif
    }

    internal record class RequestResponse : IDisposable
    {
        internal required HttpResponseMessage ResponseMessage { get; init; }

        internal required TraktResponseHeaders TraktHeaders { get; init; }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
                ResponseMessage.Dispose();
        }
    }

    internal record class ContentRequestResponse : RequestResponse
    {
        internal required Stream ResponseContentStream { get; init; }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                ResponseContentStream.Dispose();

            base.Dispose(disposing);
        }
    }
}
