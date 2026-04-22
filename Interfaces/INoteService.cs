using NotesApi.Models;

namespace NotesApi.Interfaces
{
    public interface INoteService
    {
        List<Note> GetAll();
        void Add (Note note);
        void Delete(int id);
        void Update(Note note);
    }
}
