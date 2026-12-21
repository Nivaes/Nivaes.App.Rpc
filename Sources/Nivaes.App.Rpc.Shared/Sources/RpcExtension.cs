using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

namespace Nivaes.App.Rpc;

internal static class RpcExtension
{
    [DebuggerHidden]
    public static uint RepositoryHash(this string value)
    {
        var bytes = Encoding.UTF8.GetBytes(value);
        var hash = SHA256.HashData(bytes);

        return BitConverter.ToUInt32(hash, 0);
    }
}
