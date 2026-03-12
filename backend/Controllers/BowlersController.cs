using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Models;

namespace backend.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BowlersController : ControllerBase
    {
        private BowlingLeagueContext _context;

        public BowlersController(BowlingLeagueContext temp)
        {
            _context = temp;
        }

        [HttpGet]
        public IActionResult GetBowlers()
        {
            var bowlers = _context.Bowlers
                .Include(b => b.Team)
                .Where(b => b.Team != null &&
                            (b.Team.TeamName == "Marlins" || b.Team.TeamName == "Sharks"))
                .Select(b => new
                {
                    bowlerID = b.BowlerID,
                    bowlerFirstName = b.BowlerFirstName,
                    bowlerMiddleInit = b.BowlerMiddleInit,
                    bowlerLastName = b.BowlerLastName,
                    teamName = b.Team!.TeamName,
                    bowlerAddress = b.BowlerAddress,
                    bowlerCity = b.BowlerCity,
                    bowlerState = b.BowlerState,
                    bowlerZip = b.BowlerZip,
                    bowlerPhoneNumber = b.BowlerPhoneNumber
                })
                .ToList();

            return Ok(bowlers);
        }
    }
}