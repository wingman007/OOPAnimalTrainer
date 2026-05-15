using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAnimalTrainer
{
    internal abstract class Animal
    {
        public string Name { get; set; }
        public int Age { get; set; }

        protected Animal(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public abstract override string ToString();
    }
}
