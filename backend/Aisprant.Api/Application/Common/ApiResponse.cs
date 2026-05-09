namespace Aisprant.Api.Application.Common;

public sealed record ApiResponse<T>(T Data, string Message = "OK");
