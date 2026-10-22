namespace GymManagement.BLL.Common
{
    public sealed record Result(
        bool success,
        string? errorMessage = null,
        ResultKind kind = ResultKind.Ok
    )
    {
        public static Result Ok() => new(true);

        public static Result Fail(string message, ResultKind kind = ResultKind.Conflict) =>
            new(false, message, kind);

        public static Result NotFound(string? message = "Not Found") =>
            new(false, message, ResultKind.NotFound);

        public static Result Validation(string message) =>
            new(false, message, ResultKind.ValidationFaild);
    }

    public sealed record Result<TResult>(
        bool success,
        TResult? value = default,
        string? errorMessage = null,
        ResultKind kind = ResultKind.Ok
    )
    {
        public static Result<TResult> Ok(TResult value) => new(true, value);

        public static Result<TResult> Fail(string message, ResultKind kind = ResultKind.Conflict) =>
            new(false, errorMessage: message, kind: kind);

        public static Result<TResult> NotFound(string? message = "Not Found") =>
            new(false, errorMessage: message, kind: ResultKind.NotFound);
    }
}
