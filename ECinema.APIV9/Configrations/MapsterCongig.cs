using Mapster;

namespace ECinema.APIV9.Configrations
{
    public static class MapsterCongig
    {
        public static void RegisterMapsterConfig(this IServiceCollection services)
        {
            //TypeAdapterConfig<ApplicationUser, ApplicationUserVM>
            //        .NewConfig()
            //        .Map(d => d.FullName, s => $"{s.FirstName} {s.LastName}")
            //        .TwoWays();
        }
    }
}
