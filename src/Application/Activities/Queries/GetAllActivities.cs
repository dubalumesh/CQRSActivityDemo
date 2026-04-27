using Application.Contracts;
using Application.DTOs;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wolverine;
using Wolverine.Attributes;

namespace Application.Activities.Queries
{
    public class GetAllActivities
    {
        public record Query;

        [WolverineHandler]

        public class Handler(IActivityRepository activityRepository)
        {
            public async Task<List<ActivityDTO>> Handle(Query query)
            {
                var activityList = await activityRepository.GetAllAsync();
                return activityList.Adapt<List<ActivityDTO>>();
            }
        }
    }



}
