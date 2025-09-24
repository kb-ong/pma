using System.Security.Cryptography;
using System.Text;

namespace Micro.Service.Core.Utilities
{
    public class RandomCodeGenerator
    {
        public static string Generate(int codeLength, string codePattern)
        {
            RNGCryptoServiceProvider _objCrypto = new RNGCryptoServiceProvider();
            StringBuilder _sbResult = new StringBuilder(codeLength);
            string _strCharList = codePattern;
            char[] _aryChars = new char[62];

            //Convert the list of characters into char[62]
            _aryChars = _strCharList.ToCharArray();

            //Create a byte[] with maxSize
            byte[] _aryRan = new byte[codeLength];

            //Fill up the byte[] with random non-zero value using RNGCryptoServiceProvider.GetNonZeroBytes()
            _objCrypto.GetNonZeroBytes(_aryRan);

            //Choose a char based on the random value (use % to narrow down the range to below 62)
            foreach (byte b in _aryRan)
                _sbResult.Append(_aryChars[b % (_aryChars.Length - 1)]);

            return _sbResult.ToString();
        }
    }
}
