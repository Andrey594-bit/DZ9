using System;
namespace DZ9
{
    public interface ICipher
    {
        string Encode(string sourceText);
        string Decode(string encodedText);
    }
}
