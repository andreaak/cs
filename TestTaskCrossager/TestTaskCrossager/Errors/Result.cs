using TestTaskCrossager.Exceptions;

namespace TestTaskCrossager.Errors
{
    public enum SuccessStatus
    {
        Ok,
        Created
    }

    public class Result
    {
        public bool IsSuccess => Error is null;

        public Error? Error { get; init; }

        public static Result Success() => new() { };

        public static Result Failure(ErrorCode code, string message = "") =>
            new()
            {
                Error = new Error
                {
                    Code = code,
                    Message = message
                }
            };
    }


    public sealed class Result<T> : Result
    {
        public T? Value { get; init; }

        public static Result<T> Success(T value) =>
            new()
            {
                Value = value
            };

        public static new Result<T> Failure(ErrorCode code, string message = "") =>
            new()
            {
                Error = new Error
                { 
                    Code = code,
                    Message = message
                }
            };
    }

    public sealed class Error
    {
        public ErrorCode Code { get; init; }

        public string? Message { get; init; }
    }
}
