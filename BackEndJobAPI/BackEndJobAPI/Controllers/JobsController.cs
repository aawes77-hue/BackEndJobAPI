using BackEndJobAPI.Data;
using BackEndJobAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobTrackerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobsController : ControllerBase
    {
        private readonly JobContext _context;

        public JobsController(JobContext context)
        {
            _context = context;
        }

        // GET: api/jobs/list (Candidate/Admin can view all jobs)
        [HttpGet("list")]
        public async Task<ActionResult<IEnumerable<Job>>> GetJobs()
        {
            return await _context.Jobs.ToListAsync();
        }

        // GET: api/jobs/{id} (View single job)
        [HttpGet("{id}")]
        public async Task<ActionResult<Job>> GetJob(int id)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job == null) return NotFound();
            return job;
        }

        // POST: api/jobs/create (Admin can create new job)
        [HttpPost("create")]
        public async Task<IActionResult> CreateJob([FromBody] Job job)
        {
            if (job == null)
                return BadRequest(new { message = "Invalid job details." });

            if (string.IsNullOrEmpty(job.Status))
                job.Status = "Pending";

            _context.Jobs.Add(job);
            await _context.SaveChangesAsync();

            // ✅ Pura job object wapas bhejo
            return Ok(new
            {
                message = "Job posted successfully!",
                job = job
            });
        }

        // PUT: api/jobs/{id} (Update existing job)
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateJob(int id, Job job)
        {
            if (id != job.Id) return BadRequest();

            _context.Entry(job).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Jobs.Any(e => e.Id == id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // DELETE: api/jobs/{id} (Delete a job)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteJob(int id)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job == null) return NotFound();

            _context.Jobs.Remove(job);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
