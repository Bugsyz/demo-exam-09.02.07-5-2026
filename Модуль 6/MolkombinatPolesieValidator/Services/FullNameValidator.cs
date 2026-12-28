namespace MolkombinatPolesieValidator.Services;

public class FullNameValidator
{
    // спецсимвол - все, кроме букв, цифр, пробела и дефиса
    public bool HasSpecialSymbols(string fullName)
    {
        return fullName.Any(c => !char.IsLetterOrDigit(c) && c != ' ' && c != '-');
    }

    public bool HasDigits(string fullName)
    {
        return fullName.Any(char.IsDigit);
    }
}
