namespace MadLibsApp.Models;

using SQLite;
using System.Collections.Generic;

[Table("stories")]
public class Story
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public string Template { get; set; } = string.Empty;

    [Ignore]
    public List<StoryBlank> Blanks { get; set; } = new();
}