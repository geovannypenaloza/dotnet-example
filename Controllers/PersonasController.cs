using Microsoft.AspNetCore.Mvc;
using Persona.Models;


namespace Persona.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PersonasController : ControllerBase
    {
        // "Base de datos" en memoria
        private static readonly List<PersonaModel> personas = new()
        {
            new PersonaModel { Id = 1, Nombre = "Juan" },
            new PersonaModel { Id = 2, Nombre = "Ana" }
        };

        // GET: api/personas
        [HttpGet]
        public ActionResult<IEnumerable<PersonaModel>> Get()
        {
            return Ok(personas);
        }

        // GET: api/personas/1
        [HttpGet("{id}")]
        public ActionResult<PersonaModel> Get(int id)
        {
            var persona = personas.FirstOrDefault(p => p.Id == id);
            if (persona == null) return NotFound();
            return Ok(persona);
        }

        // POST: api/personas
        [HttpPost]
        public ActionResult<PersonaModel> Post([FromBody] PersonaModel persona)
        {
            personas.Add(persona);
            return CreatedAtAction(nameof(Get), new { id = persona.Id }, persona);
        }

        // PUT: api/personas/1
        [HttpPut("{id}")]
        public ActionResult<PersonaModel> Put(int id, [FromBody] PersonaModel personaActualizada)
        {
            var index = personas.FindIndex(p => p.Id == id);
            if (index == -1) return NotFound();

            personas[index] = personaActualizada;
            return Ok(personaActualizada);
        }

        // DELETE: api/personas/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var persona = personas.FirstOrDefault(p => p.Id == id);
            if (persona == null) return NotFound();

            personas.Remove(persona);
            return NoContent();
        }
    }
}
