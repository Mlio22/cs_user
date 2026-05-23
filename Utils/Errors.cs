namespace Utils
{
    // create API exception for error handling for controllers
    public class ApiException : Exception
    {
        public int StatusCode { get; }
        public string ErrorCode { get; }

        public ApiException(int statusCode, string message, string errorCode)
            : base(message)
        {
            StatusCode = statusCode;
            ErrorCode = errorCode;
        }
    }

    public class BadRequestException : ApiException
    {
        public BadRequestException(string message)
            : base(StatusCodes.Status400BadRequest, message, "bad_request") { }
    }

    public class ConflictException : ApiException
    {
        public ConflictException(string message)
            : base(StatusCodes.Status409Conflict, message, "conflict") { }
    }

    public class NotFoundException : ApiException
    {
        public NotFoundException(string message)
            : base(StatusCodes.Status404NotFound, message, "not_found") { }
    }
}
