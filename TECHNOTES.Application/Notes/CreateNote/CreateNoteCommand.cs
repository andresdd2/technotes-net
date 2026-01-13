using System;
using MediatR;
using TECHNOTES.Domain.Notes;

namespace TECHNOTES.Application.Notes.CreateNote;

public class CreateNoteCommand : IRequest<NoteResponse>
{
  public required string Title { get; set; }
  public string? Content { get; set; }
  public DateTime PublishedAt { get; set; } = DateTime.Now;
  public bool IsPublished { get; set; } = false;
}