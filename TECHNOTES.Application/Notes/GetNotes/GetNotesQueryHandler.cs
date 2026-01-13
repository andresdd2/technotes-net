using System;
using Mapster;
using MediatR;
using TECHNOTES.Domain.Notes;

namespace TECHNOTES.Application.Notes.GetNotes;

public class GetNotesQueryHandler : IRequestHandler<GetNotesQuery, List<NoteResponse>>
{
  private readonly INoteRepository _noteRepository;
  
  public GetNotesQueryHandler(INoteRepository repository)
  {
    _noteRepository = repository;
  }
  
  public async Task<List<NoteResponse>> Handle(GetNotesQuery request, CancellationToken cancellationToken)
  {
    var notes = await _noteRepository.GetAllNotesAsync();
    return notes.Adapt<List<NoteResponse>>();
  }
}