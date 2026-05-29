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

            if (cpte.client != null)
            {
                _cnx.Attach(cpte.client);
            }
            _cnx.comptes.Add(cpte);
            await _cnx.SaveChangesAsync();
            return Ok(cpte);
        }

        [HttpPut("Modifier")]
        public async Task<ActionResult<List<Compte>>> Modifier(Compte rqt)
        {
            var cpte = await _cnx.comptes.FindAsync(rqt.Id);
            if (cpte == null)
                return BadRequest("Donnée introuvable");
            cpte.typCpte = rqt.typCpte;
            cpte.numCpte = rqt.numCpte;
            cpte.ClientId = rqt.ClientId;
            await _cnx.SaveChangesAsync();
            return Ok(await _cnx.comptes.ToListAsync());
        }

        [HttpDelete("Suppression")]
        public async Task<ActionResult<List<Compte>>> Supprimer(int id)
        {
            var p = await _cnx.comptes.FindAsync(id);
            if (p == null)
                return BadRequest("Donnée introuvable");
            _cnx.comptes.Remove(p);
            await _cnx.SaveChangesAsync();
            return Ok(await _cnx.comptes.ToListAsync());
        }

    }
}
