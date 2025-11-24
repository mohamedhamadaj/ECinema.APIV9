using ECinema.APIV9.DTOs.Response;
using Mapster;

namespace ECinema.APIV9.Configrations
{
    public static class MapsterCongig
    {
        public static void RegisterMapsterConfig(this IServiceCollection services)
        {
            TypeAdapterConfig<ApplicationUser, UserResponse>
                    .NewConfig()
                    .Map(d => d.FullName, s => $"{s.FirstName} {s.LastName}")
                    .TwoWays();

            TypeAdapterConfig<ApplicationUser, ApplicationUserResponse>
                    .NewConfig()
                    .Map(d => d.FullName, s => $"{s.FirstName} {s.LastName}")
                    .TwoWays();
        }
    }
}
