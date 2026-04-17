using ProjectManagementSystem.Application.Wrapper;

public class Result : IResult
{
    public bool Succeeded { get; private set; }
    public Message? Status { get; private set; }


    public static Result Success(string message = "", int code = 200)
    {
        return new Result
        {
            Succeeded = true,
            Status = new Message
            {
                Code = code,
                Text = message
            }
        };
    }


    public static Result Fail(string message = "", int code = 400)
    {
        return new Result
        {
            Succeeded = false,
            Status = new Message
            {
                Code = code,
                Text = message
            }
        };
    }





}



public class Result<T> : IResult<T>
{
    public bool Succeeded { get; private set; }
    public Message? Status { get; private set; }
    public T? Data { get; private set; }


    public static Result<T> Success(T data, string message = "", int code = 200)
    {
        return new Result<T>
        {
            Succeeded = true,
            Data = data,
            Status = new Message
            {
                Code = code,
                Text = message
            }
        };
    }


    public static Result<T> Fail(string message = "", int code = 400)
    {
        return new Result<T>
        {
            Succeeded = false,
            Status = new Message
            {
                Code = code,
                Text = message
            }
        };
    }
}