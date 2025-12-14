using Microsoft.AspNetCore.Mvc;
using React_.Net.Models;
using React_.Net.Interface;

namespace React_.Net.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientController : ControllerBase
    {
        private readonly IClientProvider _clientRepository;

        public ClientController(IClientProvider clientRepository)
        {
            _clientRepository = clientRepository;
        }

        // POST: api/Client/GetAll
        [HttpPost("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var clients = await _clientRepository.GetAllAsync();
            return Ok(clients);
        }

        // POST: api/Client/GetById
        [HttpPost("GetById")]
        public async Task<IActionResult> GetById([FromBody] int id)
        {
            var client = await _clientRepository.GetByIdAsync(id);
            if (client == null)
                return NotFound();

            return Ok(client);
        }

        [HttpPost("AddOrEdit")]
        public async Task<IActionResult> AddOrEdit([FromBody] Client client)
        {
            Console.WriteLine("AddOrEdit endpoint hit!");
            Console.WriteLine($"Client received: {client?.ClientName}");

            if (client == null)
            {
                Console.WriteLine("Client is NULL!");
                return BadRequest("Client data is null");
            }

            var result = await _clientRepository.AddOrUpdateAsync(client);
            if (result == null)
                return NotFound();

            return Ok(result);
        }
        // POST: api/Client/Delete
        [HttpPost("Delete")]
        public async Task<IActionResult> Delete([FromBody] int id)
        {
            var deleted = await _clientRepository.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return Ok(new { message = "Client deleted successfully" });
        }
    }
}
