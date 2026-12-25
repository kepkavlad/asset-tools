namespace kepkavlad.AssetTools.Editor.Replacement
{
    /// <summary>
    /// One report line: what changed after the replacement and how much it matters.
    /// </summary>
    public readonly struct ReplaceIssue
    {
        /// <summary>
        /// Creates a report line.
        /// </summary>
        /// <param name="severity">How serious the difference is.</param>
        /// <param name="message">Description of the difference.</param>
        public ReplaceIssue(ReplaceIssueSeverity severity, string message)
        {
            Severity = severity;
            Message = message;
        }

        /// <summary>
        /// How serious the difference is.
        /// </summary>
        public ReplaceIssueSeverity Severity { get; }

        /// <summary>
        /// Description of the difference.
        /// </summary>
        public string Message { get; }
    }
}