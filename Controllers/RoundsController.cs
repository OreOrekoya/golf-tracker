using Microsoft.AspNetCore.Mvc;
using GolfTracker.Models;

namespace GolfTracker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoundsController : ControllerBase
    {
        private static List<Round> _rounds = new List<Round>();
        private static int _nextId = 1;

        // GET all rounds
        [HttpGet]
        public ActionResult<IEnumerable<Round>> GetRounds()
        {
            return Ok(_rounds);
        }

        // GET a single round by ID
        [HttpGet("{id}")]
        public ActionResult<Round> GetRound(int id)
        {
            var round = _rounds.FirstOrDefault(r => r.Id == id);
            if (round == null) return NotFound();
            return Ok(round);
        }

        // POST a new round
        [HttpPost]
        public ActionResult<Round> AddRound(Round round)
        {
            round.Id = _nextId++;
            _rounds.Add(round);
            return CreatedAtAction(nameof(GetRound), new { id = round.Id }, round);
        }

        // PUT update a round
        [HttpPut("{id}")]
        public ActionResult UpdateRound(int id, Round updated)
        {
            var round = _rounds.FirstOrDefault(r => r.Id == id);
            if (round == null) return NotFound();

            round.CourseName = updated.CourseName;
            round.Date = updated.Date;
            round.Score = updated.Score;
            round.Par = updated.Par;
            round.Putts = updated.Putts;
            round.Fairways = updated.Fairways;
            round.FairwaysTotal = updated.FairwaysTotal;
            round.Notes = updated.Notes;

            return NoContent();
        }

        // DELETE a round
        [HttpDelete("{id}")]
        public ActionResult DeleteRound(int id)
        {
            var round = _rounds.FirstOrDefault(r => r.Id == id);
            if (round == null) return NotFound();

            _rounds.Remove(round);
            return NoContent();
        }

        // GET stats summary
        [HttpGet("stats")]
        public ActionResult GetStats()
        {
            if (!_rounds.Any())
                return Ok(new { message = "No rounds logged yet" });

            var stats = new
            {
                TotalRounds = _rounds.Count,
                AverageScore = Math.Round(_rounds.Average(r => r.Score), 1),
                BestScore = _rounds.Min(r => r.Score),
                AverageScoreToPar = Math.Round(_rounds.Average(r => r.ScoreToPar), 1),
                AveragePutts = Math.Round(_rounds.Average(r => r.Putts), 1),
                FairwayAccuracy = _rounds.Sum(r => r.FairwaysTotal) > 0
                    ? Math.Round((double)_rounds.Sum(r => r.Fairways) / _rounds.Sum(r => r.FairwaysTotal) * 100, 1)
                    : 0
            };

            return Ok(stats);
        }
    }
}