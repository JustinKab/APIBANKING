using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BanqueCentrale.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OperationController : ControllerBase
    {
        private static List<Operation> clients = new List<Operation>
        {
        };

        private readonly ConnexionDB _cnx;
        public OperationController(ConnexionDB cnx)
        {
            _cnx = cnx;
        }

        [HttpGet]
        public async Task<ActionResult<List<Operation>>> Get()
        {
            return Ok(await _cnx.operations.ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<List<Operation>>> Ajout(Operation op)
        {
            if (op.nature != null)
            {
                _cnx.Attach(op.nature);
            }
            _cnx.operations.Add(op);
            await _cnx.SaveChangesAsync();
            return Ok(op);
        }
    }
}
