using System;
using System.Collections.Generic;
using System.Text;

namespace MedSchedule.Application.AnimalBreeds.Commands
{
    public sealed record CreateAnimalBreedCommand(string Name, string Description);
}
