using OOPAnimalTrainer;

class Program
{
    static void Main(string[] args)
    {

        // Create an instance of the AnimalTrainer class
        AnimalTrainer trainer = new AnimalTrainer();
        // Train a dog
        Dog dog = new Dog("Buddy", 3);
        trainer.Train(dog);
        // Train a cat
        Cat cat = new Cat("Whiskers", 2);
        trainer.Train(cat);
        // Train a bird
        Bird bird = new Bird("Tweety", 1);
        trainer.Train(bird);

    }
}


