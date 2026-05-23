using System;

namespace MadLibsApp.Models;

using SQLite;

[Table("completed_stories")]
public class CompletedStory
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int StoryId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string FilledBlanks { get; set; } = string.Empty;

    public string FinalText { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}