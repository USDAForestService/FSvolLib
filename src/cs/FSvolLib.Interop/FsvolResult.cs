namespace FSvolLib.Interop;

public sealed class FsvolResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public TreeOutput? TreeOutput { get; set; }
}
