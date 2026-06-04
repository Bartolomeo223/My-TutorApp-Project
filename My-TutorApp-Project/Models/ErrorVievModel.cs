namespace My_TutorApp_Project.Models
{
    /// <summary>
    /// A Data Transfer Object (DTO) used by the framework to display generic error information.
    /// Typically used in production environments to hide sensitive stack traces while providing a reference ID for debugging.
    /// </summary>
    public class ErrorViewModel
    {
        /// <summary>
        /// The unique identifier of the HTTP request that caused the error.
        /// Useful for tracing the error in application logs.
        /// </summary>
        public string? RequestId { get; set; }

        /// <summary>
        /// A computed boolean indicating whether a Request ID is available to be displayed to the user.
        /// </summary>
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
