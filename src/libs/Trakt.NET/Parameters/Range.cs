namespace TraktNET
{
    /// <summary>A range of values, from <see cref="From" /> to <see cref="To" />, used by the filters.</summary>
    /// <typeparam name="T">The type of the values.</typeparam>
    public readonly record struct Range<T>
    {
        /// <summary>Initializes a new <see cref="Range{T}" />.</summary>
        /// <param name="from">The first value of the range.</param>
        /// <param name="to">The last value of the range.</param>
        public Range(T from, T to)
        {
            From = from;
            To = to;
        }

        /// <summary>Gets the first value of the range.</summary>
        public T From { get; }

        /// <summary>Gets the last value of the range.</summary>
        public T To { get; }
    }
}
