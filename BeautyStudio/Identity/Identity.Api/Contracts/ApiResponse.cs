namespace Identity.Api.Contracts
{
    public sealed record ApiResponse(
        bool Succeeded,
        IReadOnlyList<string> Errors);

    public sealed record ApiResponse<TData>(
        bool Succeeded,
        IReadOnlyList<string> Errors,
        TData? Data);
}
