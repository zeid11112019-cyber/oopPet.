using Pet.Interfaces;
using Pet.Lib.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet.Lib.Entities
{
    public class PetCat : AbstractPet, ICareable
    {
        private static int totalCats;
        public PetGender Gender { get; }
        public PetCat(string name, int age, PetGender gender) : base(name, age)
        {
            Gender = gender;
            totalCats++;
        }

        public static int TotalCats => totalCats;
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} (Cat) says: Meow!");
        }
        public void Climb()
        {
            Console.WriteLine($"{Name} is climbing!");
            BecomeHungry();
        }
        public void Clean()
        {
            Console.WriteLine($"{Name} has been cleaned.");
        }
        public void Play()
        {
            Console.WriteLine($"{Name} is playing with a yarn ball.");
        }
    }

}
