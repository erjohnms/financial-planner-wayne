namespace FrontEnd.Data;

public sealed record UploadFileResult(string FileName, bool Success, int ImportedCount, string? ErrorMessage);
public sealed record BulkUploadResult(IReadOnlyList<UploadFileResult> Results);
