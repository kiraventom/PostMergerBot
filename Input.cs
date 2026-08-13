namespace PostMergerBot;

public enum MediaType
{
    None,
    Photo,
    Document
}

public record Input(
    string Text = "", 
    string Caption = "", 
    MediaType MediaType = MediaType.None, 
    string MediaFileId = ""
);
