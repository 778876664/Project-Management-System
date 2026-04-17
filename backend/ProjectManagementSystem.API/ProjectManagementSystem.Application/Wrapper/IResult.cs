namespace ProjectManagementSystem.Application.Wrapper
{
    public class Message
    {
        public int Code { get; set; }
        public string Text { get; set; } = string.Empty;
    }

    public interface IResult
    {
        bool Succeeded { get; }
        Message? Status { get; }
    }

    public interface IResult<out T> : IResult
    {
        T? Data { get; }
    }
}