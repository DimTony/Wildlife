using System.Security.Cryptography;

namespace Infrastructure.Services;

public static class PasswordGenerator
{
    private const string Uppercase = "ABCDEFGHJKLMNPQRSTUVWXYZ";
    private const string Lowercase = "abcdefghijkmnopqrstuvwxyz";
    private const string Digits = "23456789";
    private const string Symbols = "!@#$%^&*()-_=+";

    public static string Generate(int length = 32)
    {
        if (length < 12)
            throw new ArgumentException(
                "Password length must be at least 12 characters.",
                nameof(length));

        var allCharacters =
            Uppercase +
            Lowercase +
            Digits +
            Symbols;

        var password = new char[length];

        // Guarantee at least one character from each category
        password[0] = GetRandomCharacter(Uppercase);
        password[1] = GetRandomCharacter(Lowercase);
        password[2] = GetRandomCharacter(Digits);
        password[3] = GetRandomCharacter(Symbols);

        for (var i = 4; i < length; i++)
        {
            password[i] = GetRandomCharacter(allCharacters);
        }

        // Shuffle so the first four positions don't reveal the categories
        Shuffle(password);

        return new string(password);
    }

    private static char GetRandomCharacter(string characters)
    {
        var index = RandomNumberGenerator.GetInt32(characters.Length);
        return characters[index];
    }

    private static void Shuffle(char[] characters)
    {
        for (var i = characters.Length - 1; i > 0; i--)
        {
            var j = RandomNumberGenerator.GetInt32(i + 1);

            (characters[i], characters[j]) =
                (characters[j], characters[i]);
        }
    }
}