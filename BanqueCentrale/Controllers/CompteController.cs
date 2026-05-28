using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BanqueCentrale.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompteController : ControllerBase
    {
        private static List<Compte> clients = new List<Compte>
        {
        };
        private readonly ConnexionDB _cnx;
        public CompteController(ConnexionDB cnx)
        {
            _cnx = cnx;
        }

        [HttpGet]
        public async Task<ActionResult<List<Client>>> Get()
        {
            return Ok(await _cnx.comptes.ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<List<Compte>>> Ajout(Compte cpte)
        {
            //_cnx.comptes.Add(cpte);
            //await _cnx.SaveChangesAsync();
            //return Ok(await _cnx.clients.ToListAsync());

            if (cpte.client != null)
            {
                _cnx.Attach(cpte.client);
            }
            _cnx.comptes.Add(cpte);
            await _cnx.SaveChangesAsync();
            return Ok(cpte);
        }
    }
}
