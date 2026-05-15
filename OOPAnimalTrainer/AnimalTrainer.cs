using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAnimalTrainer
{
    internal class AnimalTrainer
    {
        public Animal Animal { get; set; }

        public void Train(Animal animal)
        {
            Animal = animal;
            Console.WriteLine($"Training {animal}");
        }
    }
}
