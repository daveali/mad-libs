namespace MadLibsApp.Models;

using SQLite;

[Table("story_blanks")]
public class StoryBlank
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int StoryId { get; set; }

    public int Position { get; set; }

    public string Hint { get; set; } = string.Empty;

    public string PartOfSpeech { get; set; } = string.Empty;
}