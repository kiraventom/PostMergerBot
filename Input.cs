namespace PostMergerBot;

public enum MediaType
{
    None,
    Photo,
    Document
}

public record Input(
    long UserId,
    string Text = "", 
    string Caption = "", 
    MediaType MediaType = MediaType.None, 
    string MediaFileId = ""
);
