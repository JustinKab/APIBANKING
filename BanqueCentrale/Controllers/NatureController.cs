using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BanqueCentrale.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NatureController : ControllerBase
    {
        private static List<Nature> clients = new List<Nature>
        {

        };

        private readonly ConnexionDB _cnx;
        public NatureController(ConnexionDB cnx)
        {
            _cnx = cnx;
        }

        [HttpGet]
        public async Task<ActionResult<List<Nature>>> Get()
        {
            return Ok(await _cnx.natures.ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<List<Client>>> Ajout(Nature nat)
        {
            _cnx.natures.Add(nat);
            await _cnx.SaveChangesAsync();
            return Ok(await _cnx.natures.ToListAsync());
        }
    }
}
