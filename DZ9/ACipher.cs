using System;
using System.Text;
namespace DZ9
{
    public class ACipher : ICipher
    {
        private const string LatinUpperCase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string LatinLowerCase = "abcdefghijklmnopqrstuvwxyz";

        public string Encode(string sourceText)
        {
            return ShiftCharacters(sourceText, 1);
        }

        public string Decode(string encodedText)
        {
            return ShiftCharacters(encodedText, -1);
        }

        private string ShiftCharacters(string text, int shiftAmount)
        {
            StringBuilder resultBuilder = new StringBuilder(text.Length);

            foreach (char currentCharacter in text)
            {
                char shiftedCharacter = TryShiftInAlphabet(currentCharacter, LatinUpperCase, shiftAmount);
                if (shiftedCharacter != currentCharacter)
                {
                    resultBuilder.Append(shiftedCharacter);
                    continue;
                }

                shiftedCharacter = TryShiftInAlphabet(currentCharacter, LatinLowerCase, shiftAmount);
                if (shiftedCharacter != currentCharacter)
                {
                    resultBuilder.Append(shiftedCharacter);
                    continue;
                }

                resultBuilder.Append(currentCharacter);
            }

            return resultBuilder.ToString();
        }

        private static char TryShiftInAlphabet(char character, string alphabet, int shiftAmount)
        {
            int originalPosition = alphabet.IndexOf(character);
            if (originalPosition < 0)
            {
                return character;
            }

            int alphabetLength = alphabet.Length;
            int rawPosition = originalPosition + shiftAmount;
            int newPosition = rawPosition % alphabetLength;

            if (newPosition < 0)
            {
                newPosition = newPosition + alphabetLength;
            }

            return alphabet[newPosition];
        }
    }
}
