using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAnimalTrainer
{
    internal class Cat : Animal
    {
        public Cat(string name, int age) : base(name, age) { }

        public override string ToString() { 
            return string.Format("Cat: Name={0}, Age={1}", Name, Age);
        }
    }
}
