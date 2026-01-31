using HackerSpace.ServerManager.Core.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Core.Services;

public class KeyGenerator : IKeyGenerator
{
    private const int KEY_LENGTH = 64;
    private const string CHARS = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
    public string Generate()
    {
       
        using (var rng = new RNGCryptoServiceProvider())
        {
            byte[] data = new byte[KEY_LENGTH];
            rng.GetBytes(data);
            return new string(data.Select(b => CHARS[b % CHARS.Length]).ToArray());
        }
    }
}
