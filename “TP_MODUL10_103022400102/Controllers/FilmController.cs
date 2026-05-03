using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using _TP_MODUL10_103022400102.model;

namespace _TP_MODUL10_103022400102.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilmController : ControllerBase
    {
        // Menyimpan list film secara in-memory menggunakan variable static
        private static List<Film> _films = new List<Film>
        {
            new Film { Judul = "Inception", Sutradara = "Christopher Nolan", Tahun = "2010", Genre = "Sci-Fi", Rating = "9.0" },
            new Film { Judul = "Interstellar", Sutradara = "Christopher Nolan", Tahun = "2014", Genre = "Sci-Fi", Rating = "8.7" },
            new Film { Judul = "Parasite", Sutradara = "Bong Joon-ho", Tahun = "2019", Genre = "Thriller", Rating = "8.6" }
        };

        // GET: api/Film
        [HttpGet]
        public IEnumerable<Film> Get()
        {
            return _films;
        }

        // GET: api/Film/{id}
        // Catatan: 'id' di sini berfungsi sebagai 'index' dari List
        [HttpGet("{id}")]
        public Film Get(int id)
        {
            return _films[id];
        }

        // POST: api/Film
        [HttpPost]
        public void Post([FromBody] Film value)
        {
            _films.Add(value);
        }

        // DELETE: api/Film/{id}
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            _films.RemoveAt(id);
        }
    }
}
