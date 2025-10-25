using System; 
using Pet.Interfaces; 
using System.Linq;
using Pet.Lib.Entities;
using Pet.Lib.enums;
using Pet.Lib;
namespace Pet
{
    internal class Program
    {
        static PetRegistry petRegistry = new PetRegistry();

        static void Main(string[] args)
        {
            SeedDemoPets();
            Console.WriteLine("=== Welcome to the Pet Management System ===\n");
            MainMenu();
        }

        static void MainMenu()
        {
            while (true)
            {
                Console.WriteLine("\nSelect an option:");
                Console.WriteLine("1. Add a new pet");
                Console.WriteLine("2. Show all pets");
                Console.WriteLine("3. Pet actions (Feed, Clean, Play, Make Sound, Special Action)");
                Console.WriteLine("4. Remove a pet");
                Console.WriteLine("5. Show statistics");
                Console.WriteLine("6. Exit");
                Console.Write("Your choice: ");
                var choice = Console.ReadLine();
                Console.WriteLine();
                switch (choice)
                {
                    case "1": AddPetMenu(); break;
                    case "2": ShowAllPets(); break;
                    case "3": PetActionsMenu(); break;
                    case "4": RemovePetMenu(); break;
                    case "5": ShowStatistics(); break;
                    case "6": Console.WriteLine("Goodbye!"); return;
                    default: Console.WriteLine("Invalid choice. Please try again."); break;
                }
            }
        }

        static void AddPetMenu()
        {
            Console.WriteLine("Select pet type:");
            Console.WriteLine("1. Dog");
            Console.WriteLine("2. Cat");
            Console.WriteLine("3. Bird");
            Console.WriteLine("4. Fish");
            Console.Write("Your choice: ");
            var type = Console.ReadLine();
            Console.Write("Enter pet name: ");
            var name = Console.ReadLine();
            Console.Write("Enter pet age: ");
            if (!int.TryParse(Console.ReadLine(), out int age))
            {
                Console.WriteLine("Invalid age.");
                return;
            }
            Console.Write("Enter pet gender (Male/Female): ");
            var genderStr = Console.ReadLine();
            PetGender gender;
            if (!Enum.TryParse(genderStr, true, out gender))
            {
                Console.WriteLine("Invalid gender.");
                return;
            }
            AbstractPet pet = null;
            switch (type)
            {
                case "1": pet = new PetDog(name, age, gender); break;
                case "2": pet = new PetCat(name, age, gender); break;
                case "3":
                    Console.Write("Can the bird fly? (yes/no): ");
                    var canFly = Console.ReadLine().Trim().ToLower() == "yes";
                    pet = new PetBird(name, age, canFly, gender); break;
                case "4": pet = new PetFish(name, age, gender); break;
                default: Console.WriteLine("Invalid pet type."); return;
            }
            petRegistry.AddPet(pet);
            Console.WriteLine($"Pet added successfully! ID: {pet.Id}");
        }

        static void ShowAllPets()
        {
            var pets = petRegistry.GetAllPets();
            if (!pets.Any())
            {
                Console.WriteLine("No pets found.");
                return;
            }
            Console.WriteLine("\nAll pets:");
            foreach (var pet in pets)
            {
                Console.WriteLine($"ID: {pet.Id}, Name: {pet.Name}, Age: {pet.Age}, Gender: {(pet is PetDog d ? d.Gender.ToString() : pet is PetCat c ? c.Gender.ToString() : pet is PetBird b ? b.Gender.ToString() : pet is PetFish f ? f.Gender.ToString() : "Unknown")}, Type: {pet.GetType().Name}");
            }
        }

        static void PetActionsMenu()
        {
            Console.Write("Enter pet ID: ");
            var id = Console.ReadLine();
            var pet = petRegistry.GetAllPets().FirstOrDefault(p => p.Id == id);
            if (pet == null)
            {
                Console.WriteLine("Pet not found.");
                return;
            }
            Console.WriteLine($"Selected: {pet.Name} ({pet.GetType().Name})");
            Console.WriteLine("Choose action:");
            Console.WriteLine("1. Feed");
            Console.WriteLine("2. Clean");
            Console.WriteLine("3. Play");
            Console.WriteLine("4. Make Sound");
            Console.WriteLine("5. Special Action");
            Console.Write("Your choice: ");
            var action = Console.ReadLine();
            switch (action)
            {
                case "1": pet.Feed(); Console.WriteLine($"{pet.Name} has been fed."); break;
                case "2":
                    if (pet is ICareable careable1) careable1.Clean();
                    else Console.WriteLine("This pet cannot be cleaned.");
                    break;
                case "3":
                    if (pet is ICareable careable2) careable2.Play();
                    else Console.WriteLine("This pet cannot play.");
                    break;
                case "4": pet.MakeSound(); break;
                case "5":
                    if (pet is PetDog dog) dog.Fetch();
                    else if (pet is PetCat cat) cat.Climb();
                    else if (pet is PetBird bird) bird.Fly();
                    else if (pet is PetFish fish) fish.Swim();
                    else Console.WriteLine("No special action for this pet.");
                    break;
                default: Console.WriteLine("Invalid action."); break;
            }
        }

        static void RemovePetMenu()
        {
            Console.Write("Enter pet ID to remove: ");
            var id = Console.ReadLine();
            var pet = petRegistry.GetAllPets().FirstOrDefault(p => p.Id == id);
            if (pet == null)
            {
                Console.WriteLine("Pet not found.");
                return;
            }
            petRegistry.RemovePet(id);
            Console.WriteLine($"Pet {pet.Name} removed successfully.");
        }

        static void ShowStatistics()
        {
            Console.WriteLine($"Total Dogs: {PetDog.TotalDogs}");
            Console.WriteLine($"Total Cats: {PetCat.TotalCats}");
            Console.WriteLine($"Total Birds: {PetBird.TotalBirds}");
            Console.WriteLine($"Total Fish: {PetFish.TotalFish}");
            Console.WriteLine($"Total Pets: {petRegistry.GetAllPets().Count}");
        }

        static void SeedDemoPets()
        {
            petRegistry.AddPet(new PetDog("Rex", 5, PetGender.Male));
            petRegistry.AddPet(new PetCat("Whiskers", 3, PetGender.Female));
            petRegistry.AddPet(new PetBird("Tweety", 1, true, PetGender.Female));
            petRegistry.AddPet(new PetFish("Goldie", 2, PetGender.Female));
        }
    }
}
