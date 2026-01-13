using System.Threading.Tasks;

namespace RunNEL.Core.Utils;

public static class CrcSalt
{
    private const string Salt = "EFD76BB364D9C8BD90767B6F51F574F3";
    public static string GetCached() => Salt;

}
