using System.Collections.Generic;

namespace BikeDealerWebAPI.Services.Dto
{
    // NEW: result wrapper that includes typed data (e.g. raw invite token in development)
    public class AuthResultWithData<T>
    {
        public bool Success { get; set; }
        public IEnumerable<string>? Errors { get; set; }
        public T? Data { get; set; }

        public static AuthResultWithData<T> SuccessResult(T data)
            => new AuthResultWithData<T> { Success = true, Data = data };

        public static AuthResultWithData<T> Failure(IEnumerable<string> errors)
            => new AuthResultWithData<T> { Success = false, Errors = errors };
    }
}
