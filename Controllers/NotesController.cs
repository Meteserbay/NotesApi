using Microsoft.AspNetCore.Mvc;
using NotesApi.Interfaces;
using NotesApi.Models;
using NotesApi.Services;

namespace NotesApi.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class NotesController:ControllerBase
    {
        private readonly INoteService _service;

        public NotesController(INoteService service)
        {
            _service = service;
        }

        [HttpGet]
        public List<Note> getAll()
        {
            return _service.GetAll();
        }

        [HttpPost]
        public void Add(Note note)
        {
            _service.Add(note);
        }

        [HttpPut]
        public void Update(Note note)
        {
            _service.Update(note);
        }

        [HttpDelete]
        public void Delete(int id) {
            _service.Delete(id);
        }
    }
}
