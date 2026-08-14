namespace Domain.Common;

public interface IResult
{
    bool IsSuccess { get; }

    Error? Error { get; }
}