using Pet.Interfaces;
using Pet.Lib.enums;
using System;
namespace Pet.Lib.Entities
{
    public class PetBird : AbstractPet, ICareable
    {
        private static int totalBirds;
        public bool CanFly { get; private set; }
        public PetGender Gender { get; }
        public PetBird(string name, int age, bool canFly, PetGender gender) : base(name, age)
        {
            CanFly = canFly;
            Gender = gender;
            totalBirds++;
        }

        public static int TotalBirds => totalBirds;
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} (Bird) says: Tweet!");
            BecomeHungry();
        }
        public void Fly()
        {
            if (CanFly)
                Console.WriteLine($"{Name} is flying!");
            else
                Console.WriteLine($"{Name} cannot fly!");
            BecomeHungry();
        }
        public void Clean()
        {
            Console.WriteLine($"{Name} has been cleaned.");
        }
        public void Play()
        {
            Console.WriteLine($"{Name} is playing with a mirror.");
        }
    }

}
