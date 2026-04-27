
using Application.Activities.Commands;
using Application.Activities.Queries;
using Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{

    public class ActivitiesController : BaseApiController
    {
        [HttpGet("{id}")]
        public async Task<ActionResult<ActivityDTO>> GetActivity(string id)
        {
            return await Bus.InvokeAsync<ActivityDTO>(new GetActivityDetails.Query() { Id = id });
        }

        [HttpGet]
        public async Task<ActionResult<List<ActivityDTO>>> GetAll()
        {
            return await Bus.InvokeAsync<List<ActivityDTO>>(new GetAllActivities.Query());
        }

        [HttpPost]
        public async Task<ActionResult<string>> CreateActivity([FromBody] ActivityDTO activityDTO)
        {
            return await Bus.InvokeAsync<string>(new CreateActivity.Command(activityDTO));
        }
        [HttpPut]
        public async Task<ActionResult> EditActivity(ActivityDTO activity)
        {
            await Bus.InvokeAsync(new EditActivity.Command(activity));
            return NoContent();
        }

    }
}
