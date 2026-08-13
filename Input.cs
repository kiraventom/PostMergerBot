namespace PostMergerBot;

public enum MediaType
{
    None,
    Photo,
    Document
}

public class Input
{
    public string Text { get; set; } = string.Empty;
    public string Caption { get; set; } = string.Empty;
    public MediaType MediaType { get; set; } = MediaType.None;
    public string MediaFileId { get; set; } = string.Empty;
}
