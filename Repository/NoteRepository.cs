using Microsoft.Data.SqlClient;
using NotesApi.Models;

namespace NotesApi.Data
{
    public class NoteRepository
    {
        private readonly string _connectionString;

        public NoteRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        public List<Note> GetAll()
        {
            var notes = new List<Note>();

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                var cmd = new SqlCommand("SELECT * FROM Notes", conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    notes.Add(new Note
                    {
                        id = (int)reader["Id"],
                        Title = reader["Title"].ToString(),
                        Content = reader["Content"].ToString(),
                        CreatedDate = (DateTime)reader["CreatedDate"]
                    });
                }
            }

            return notes;
        }

        public void Add(Note note)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                var cmd = new SqlCommand(
                    "INSERT INTO Notes (Title, Content, CreatedDate) VALUES (@t,@c,@d)",
                    conn);

                cmd.Parameters.AddWithValue("@t", note.Title);
                cmd.Parameters.AddWithValue("@c", note.Content);
                cmd.Parameters.AddWithValue("@d", DateTime.Now);

                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                var cmd = new SqlCommand("DELETE FROM Notes WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Note note)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                var cmd = new SqlCommand(
                    "UPDATE Notes SET Title=@t, Content=@c WHERE Id=@id",
                    conn);

                cmd.Parameters.AddWithValue("@t", note.Title);
                cmd.Parameters.AddWithValue("@c", note.Content);
                cmd.Parameters.AddWithValue("@id", note.id);

                cmd.ExecuteNonQuery();
            }
        }
    }
}