using BanqueCentrale.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BanqueCentrale.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private static List<Client> clients = new List<Client>
        {

        };

        private readonly ConnexionDB _cnx;
        public ClientController(ConnexionDB cnx)
        {
            _cnx = cnx;
        }


        [HttpGet]
        public async Task<ActionResult<List<Client>>> Get()
        {
            return Ok(await _cnx.clients.ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<List<Client>>> Ajout(Client clt)
        {
            _cnx.clients.Add(clt);
            await _cnx.SaveChangesAsync();
            return Ok(await _cnx.clients.ToListAsync());
        }
    }
}
