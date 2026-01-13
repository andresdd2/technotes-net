using System;

namespace TECHNOTES.Components.Pages;

public class NoteModel
{
  public int Id { get; set; }
  public required string Title { get; set; } = string.Empty;
  public string? Content { get; set; }
  public DateTime? PublishedAt { get; set; }
  public bool IsPublished { get; set; } = false;
}