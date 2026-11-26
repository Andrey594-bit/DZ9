using System;
using System.Collections.Generic;
using System.Text;

namespace DZ9
{
    public class BCipher : ICipher
    {
        private const string LatinUpperCase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string LatinLowerCase = "abcdefghijklmnopqrstuvwxyz";

        public string Encode(string sourceText)
        {
            return MirrorCharacters(sourceText);
        }

        public string Decode(string encodedText)
        {
            return MirrorCharacters(encodedText);
        }

        private string MirrorCharacters(string text)
        {
            StringBuilder resultBuilder = new StringBuilder(text.Length);

            foreach (char currentCharacter in text)
            {
                char mirroredCharacter = TryMirrorInAlphabet(currentCharacter, LatinUpperCase);
                if (mirroredCharacter != currentCharacter)
                {
                    resultBuilder.Append(mirroredCharacter);
                    continue;
                }

                mirroredCharacter = TryMirrorInAlphabet(currentCharacter, LatinLowerCase);
                if (mirroredCharacter != currentCharacter)
                {
                    resultBuilder.Append(mirroredCharacter);
                    continue;
                }

                resultBuilder.Append(currentCharacter);
            }

            return resultBuilder.ToString();
        }

        private static char TryMirrorInAlphabet(char character, string alphabet)
        {
            int originalPosition = alphabet.IndexOf(character);
            if (originalPosition < 0)
            {
                return character;
            }

            int mirroredPosition = alphabet.Length - 1 - originalPosition;
            return alphabet[mirroredPosition];
        }
    }
}
