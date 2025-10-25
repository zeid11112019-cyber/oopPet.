using Pet.Interfaces;
using Pet.Lib.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet.Lib.Entities
{
    public class PetFish : AbstractPet, ICareable
    {
        private static int totalFish;
        public PetGender Gender { get; }

        public PetFish(string name, int age, PetGender gender) : base(name, age)
        {
            Gender = gender;
            totalFish++;
        }

        public static int TotalFish => totalFish;
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} (Fish) makes bubbles!");
            BecomeHungry();
        }
        public void Swim()
        {
            Console.WriteLine($"{Name} is swimming in the tank.");
            BecomeHungry();
        }
        public void Clean()
        {
            Console.WriteLine($"{Name}'s tank has been cleaned.");
        }
        public void Play()
        {
            Console.WriteLine($"{Name} is playing with water bubbles.");
        }
    }
}
