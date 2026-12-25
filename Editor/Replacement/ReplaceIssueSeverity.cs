namespace kepkavlad.AssetTools.Editor.Replacement
{
    /// <summary>
    /// Severity of a difference in the replacement report.
    /// </summary>
    public enum ReplaceIssueSeverity
    {
        /// <summary>
        /// Nothing is broken.
        /// </summary>
        Info,

        /// <summary>
        /// Worth checking by hand.
        /// </summary>
        Warning,

        /// <summary>
        /// Something is most likely broken.
        /// </summary>
        Error
    }
}