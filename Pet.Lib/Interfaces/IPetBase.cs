using System;

namespace Pet.Lib.Interfaces
{
    public interface IPetBase
    {
        string Name { get; set; }
        int Age { get; set; }
        void MakeSound();
        void Feed();
        bool IsHungry { get; }
    }
}