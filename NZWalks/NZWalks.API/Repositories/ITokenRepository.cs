using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using StructureMap.Pipeline;

namespace NZWalks.API.Repositories
{
    public interface ITokenRepository
    {
        string CreatJWTToken(IdentityUser user, List<string> roles);
    }
}
