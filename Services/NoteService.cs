using NotesApi.Data;
using NotesApi.Interfaces;
using NotesApi.Models;

namespace NotesApi.Services
{
    public class NoteService : INoteService
    {
        private readonly NoteRepository _repo;

        public NoteService(NoteRepository repo)
        {
            _repo = repo;
        }

        public List<Note> GetAll()
        {
            return _repo.GetAll();
        }

        public void Add(Note note)
        {
            if (string.IsNullOrWhiteSpace(note.Title))
                throw new Exception("Title boş olamaz");

            if (string.IsNullOrWhiteSpace(note.Content))
                throw new Exception("Content boş olamaz");

            note.CreatedDate = DateTime.Now;

            _repo.Add(note);
        }

        public void Update(Note note)
        {
            if (note.id <= 0)
                throw new Exception("Geçersiz Id");

            if (string.IsNullOrWhiteSpace(note.Title))
                throw new Exception("Title boş olamaz");

            if (string.IsNullOrWhiteSpace(note.Content))
                throw new Exception("Content boş olamaz");

            _repo.Update(note);
        }

        public void Delete(int id)
        {
            if (id <= 0)
                throw new Exception("Geçersiz Id");

            _repo.Delete(id);
        }
    }
}