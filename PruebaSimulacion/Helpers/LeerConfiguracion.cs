namespace PruebaSimulacion.Helpers
{
    public class LeerConfiguracion
    {

        public string GetConexion()
        {
            var builder = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            var configuration = builder.Build();
            return configuration["DefaultConnection"];

        }
    }
}
