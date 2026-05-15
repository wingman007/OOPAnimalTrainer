using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAnimalTrainer
{
    internal class Bird : Animal
    {
        public Bird(string name, int age) : base(name, age)
        {
        }

        public override string ToString()
        {
            return $"Bird: {Name}, Age: {Age}";
        }
    }
}
