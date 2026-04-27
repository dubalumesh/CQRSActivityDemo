using Application.Contracts;
using Application.DTOs;
using Mapster;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Activities.Queries
{
    public class GetActivityDetails
    {

        public record Query
        {
            public required string Id { get; set; }
        }

        public class Handler(IActivityRepository repository)
        {
            public async Task<ActivityDTO> Handle(Query query)
            {
                var model = await repository.GetByIdAsync(query.Id);
                return model.Adapt<ActivityDTO>();

            }



        }
    }
}
