using System.Collections.Generic;

namespace BikeDealerWebAPI.Services.Dto
{
    /// <summary>
    /// Simple result wrapper used by authentication operations.
    /// Contains Success flag and optional list of error messages.
    /// Use AuthResultWithData&lt;T&gt; when you also need to return data.
    /// </summary>
    public class AuthResult
    {
        public bool Success { get; set; }
        public IEnumerable<string>? Errors { get; set; }

        // Convenience factory for success results
        public static AuthResult CreateSuccess()
            => new AuthResult { Success = true };

        // Convenience factory for failures
        public static AuthResult CreateFailure(IEnumerable<string> errors)
            => new AuthResult { Success = false, Errors = errors };

        // Overload for simple single-error calls
        public static AuthResult CreateFailure(params string[] errors)
            => CreateFailure((IEnumerable<string>)errors);
    }
}
