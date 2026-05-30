using Microsoft.AspNetCore.WebUtilities;
using System.Security.Cryptography;

namespace arcana_exchange_cs.Utils;

public static class VerificationCodeGenerator
{
    public static string GenerateCode()
    {
        var bytes = new byte[15];
        RandomNumberGenerator.Fill(bytes);
        return "arc-" + WebEncoders.Base64UrlEncode(bytes);
    }
}
