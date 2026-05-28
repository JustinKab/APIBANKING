using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BanqueCentrale.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MouvementController : ControllerBase
    {
        private static List<Mouvement> clients = new List<Mouvement>
        {
        };
        private readonly ConnexionDB _cnx;
        public MouvementController(ConnexionDB cnx)
        {
            _cnx = cnx;
        }

        [HttpGet]
        public async Task<ActionResult<List<Mouvement>>> Get()
        {
            return Ok(await _cnx.mouvements.ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<List<Mouvement>>> Ajout(Mouvement mouv)
        {
            
            if (mouv.compte != null && mouv.operation != null)
            {
                _cnx.Attach(mouv.compte);
                _cnx.Attach(mouv.operation);
            }
            
            
            _cnx.mouvements.Add(mouv);
            await _cnx.SaveChangesAsync();
            return Ok(mouv);
        }
    }
}
