using System;
using System.Collections.Generic;
using System.Linq;
using Pet.Lib;

namespace Pet.Lib
{
    public class PetRegistry
    {
        private readonly List<AbstractPet> pets;

        public PetRegistry()
        {
            pets = new List<AbstractPet>();
        }

        public void AddPet(AbstractPet pet)
        {
            if (pet == null)
                throw new ArgumentNullException(nameof(pet));

            pets.Add(pet);
            pet.OnPetHungry += Pet_OnPetHungry;
        }

        public void RemovePet(string id)
        {
            var pet = pets.FirstOrDefault(p => p.Id == id);
            if (pet != null)
            {
                pet.OnPetHungry -= Pet_OnPetHungry;
                pets.Remove(pet);
            }
        }

        public IReadOnlyList<AbstractPet> GetAllPets()
        {
            return pets.AsReadOnly();
        }

        private void Pet_OnPetHungry(object sender, EventArgs e)
        {
            var pet = sender as AbstractPet;
            if (pet != null)
            {
                Console.WriteLine($"Alert: {pet.Name} is hungry!");
            }
        }

        public void FeedAllPets()
        {
            foreach (var pet in pets)
            {
                pet.Feed();
                Console.WriteLine($"{pet.Name} has been fed.");
            }
        }
    }
}