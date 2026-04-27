using Application.Contracts;
using Application.DTOs;
using Domain;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Activities.Commands
{
    public class CreateActivity
    {
        public record Command(ActivityDTO activityDTO);

        public class Handler(IActivityRepository repository)
        {
            public async Task<string> Handle(Command command)
            {
                var NewActivity = await repository.AddAsync(command.activityDTO.Adapt<Activity>());
                return NewActivity.Id;
            }
        }
    }
}
