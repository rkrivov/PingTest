namespace PingTest.Results
{
    public class Result<TResult>
    {
        private bool isSuccess = false;
        private TResult? data = default;
        private Exception? exception = null;
        private string message = string.Empty;

        public bool IsSuccess { get { return isSuccess; } }
        public TResult? Data { get { return data; } }
        public Exception? Exception { get { return exception; } }
        public string Message { get { return message; } }

        private Result() { }

        public static Result<TResult> Success(bool success, TResult result) => new Result<TResult>
        {
            isSuccess = success,
            data = result,
            exception = null,
            message = string.Empty
        };
        public static Result<TResult> Success(TResult result) => new Result<TResult>
        {
            isSuccess = true,
            data = result,
            exception = null,
            message = string.Empty
        };
        public static Result<TResult> Failure(Exception exception) => new Result<TResult>
        {
            isSuccess = false,
            data = default,
            exception = exception,
            message = exception.ToString()
        };
        public static Result<TResult> Failure(string message) => new Result<TResult>
        {
            isSuccess = false,
            data = default,
            exception = null,
            message = message
        };
    }
}
