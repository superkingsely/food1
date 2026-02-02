using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Entities.DataTransferObjects
{
    public static class HashUtility{

        public static Dictionary<string, byte[]> GenerateHash(string str)
        {
            byte[] strHash;
            byte[] strSalt;
            using (var hash = new HMACSHA512())
            {
                strSalt = hash.Key;
                strHash = hash.ComputeHash(Encoding.UTF8.GetBytes(str));
            }

            var result = new Dictionary<string, byte[]>();
            result.Add("Salt", strSalt);
            result.Add("Hash", strHash);

            return result;
        }

        public static bool CompareHash(byte[] strHash, byte[] strSalt, string str)
        {
            using (var hash = new HMACSHA512(strSalt))
            {
                var newHash = hash.ComputeHash(Encoding.UTF8.GetBytes(str));
                for (int i = 0; i < newHash.Length; i++)
                {
                    if (strHash[i] != newHash[i])
                        return false;
                }
            }

            return true;
        }
    }
}
