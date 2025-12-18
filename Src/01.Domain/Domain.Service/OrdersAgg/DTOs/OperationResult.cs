public class OperationResult
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; }
    public object Data { get; set; }

    public static OperationResult SuccessResult(string message = null, object data = null)
    {
        return new OperationResult
        {
            IsSuccess = true,
            Message = message,
            Data = data
        };
    }

    public static OperationResult FailureResult(string message = null)
    {
        return new OperationResult
        {
            IsSuccess = false,
            Message = message
        };
    }
}