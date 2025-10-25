namespace Pet.Lib.Validators
{
    public static class PetValidator
    {
        public static bool IsValidAge(int age)
        {
            return age >= 0 && age <= 30;
        }

        public static bool IsValidName(string name)
        {
            return !string.IsNullOrWhiteSpace(name) && name.Length >= 2;
        }
    }
}