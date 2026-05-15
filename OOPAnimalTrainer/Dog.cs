using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAnimalTrainer
{
    internal class Dog : Animal
    {
        public Dog(string name, int age) : base(name, age) { }
        public override string ToString()
        {
            return string.Format("Dog: Name={0}, Age={1}", Name, Age);
        }
    }
}
