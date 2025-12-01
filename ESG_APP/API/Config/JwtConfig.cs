public static class JwtConfig
{
    public static void AddJwtConfiguration(IServiceCollection services, IConfiguration config)
    {
        services
            .AddAuthentication()
            .AddJwtBearer();
    }
}