using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BanqueCentrale.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MouvementController : ControllerBase
    {
        private static List<Mouvement> mouvements = new List<Mouvement>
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

        [HttpGet("rechercheParNom")]
        public async Task<IActionResult> GetNomClientCompte(string noms)
        {
            if (string.IsNullOrWhiteSpace(noms))
            {
                return BadRequest("Le nom est requis");
            }

            var resultat = await _cnx.mouvements.Where(m => m.compte.client.nom.Contains(noms))
                .GroupBy(m => new { m.compte.client.nom, m.compte.client.postn, m.compte.client.pren, m.unitMon,m.compte.numCpte,m.compte.typCpte })
                .Select(groupe => new
                {
                    nom = groupe.Key.nom,
                    postn = groupe.Key.postn,
                    pren = groupe.Key.pren,
                    numCpte= groupe.Key.numCpte,
                    typCpte = groupe.Key.typCpte,
                    TotalMontant = groupe.Sum(m => m.montant)+""+ groupe.Key.unitMon
                }).ToListAsync();
            if(resultat.Count > 0)
            {
                return Ok(resultat);
            }
            else
            {
                return BadRequest("Aucune transaction effectuée par: "+noms);
            }   
        }
    }
}
