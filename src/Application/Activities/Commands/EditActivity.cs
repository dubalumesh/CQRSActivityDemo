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
    public class EditActivity
    {
        public record Command(ActivityDTO activityDTO);

        public class Handler(IActivityRepository repository)
        {
            public async Task Handle(Command command)
            {
                await repository.UpdateAsync(command.activityDTO.Adapt<Activity>());
            }
        }
    }
}
