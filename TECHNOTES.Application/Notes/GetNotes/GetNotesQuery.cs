using System;
using MediatR;
using TECHNOTES.Domain.Notes;

namespace TECHNOTES.Application.Notes.GetNotes;

public class GetNotesQuery : IRequest<List<NoteResponse>>
{
  
}