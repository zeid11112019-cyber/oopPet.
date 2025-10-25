using Pet.Interfaces;
using Pet.Lib.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet.Lib.Entities
{
    public class PetDog : AbstractPet, ICareable
    {
        private static int totalDogs;
        public PetGender Gender { get; }
        public PetDog(string name, int age, PetGender gender) : base(name, age)
        {
            Gender = gender;
            totalDogs++;
        }

        public static int TotalDogs => totalDogs;
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} (Dog) says: Woof!");
            BecomeHungry();
        }
        public void Fetch()
        {
            Console.WriteLine($"{Name} is fetching the ball!");
            BecomeHungry();
        }

        public void Clean()
        {
            Console.WriteLine($"{Name} has been cleaned.");
        }
        public void Play()
        {
            Console.WriteLine($"{Name} is playing happily.");
        }
    }


}
