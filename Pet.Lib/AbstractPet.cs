using System;
using Pet.Interfaces;
using Pet.Lib.Interfaces;

namespace Pet.Lib
{
    public delegate void PetHungryEventHandler(object sender, EventArgs e);

    public abstract class AbstractPet : IPetBase
    {
        private string name;
        private int age;
        private bool isHungry;
        private readonly string id;

        public event PetHungryEventHandler OnPetHungry;

        protected AbstractPet(string name, int age)
        {
            this.id = Guid.NewGuid().ToString();
            this.Name = name;
            this.Age = age;
            this.isHungry = false;
        }

        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("Name cannot be empty");
                name = value;
            }
        }

        public int Age
        {
            get => age;
            set
            {
                if (!Validators.PetValidator.IsValidAge(value))
                    throw new ArgumentException("Invalid age");
                age = value;
            }
        }

        public string Id => id;

        public bool IsHungry
        {
            get => isHungry;
            protected set
            {
                isHungry = value;
                if (value)
                    OnPetHungry?.Invoke(this, EventArgs.Empty);
            }
        }

        public abstract void MakeSound();

        public virtual void Feed()
        {
            IsHungry = false;
        }

        protected virtual void BecomeHungry()
        {
            IsHungry = true;
        }
    }
}