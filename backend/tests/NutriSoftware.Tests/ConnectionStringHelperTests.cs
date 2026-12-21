using Npgsql;
using NutriSoftware.Infrastructure.Data;

namespace NutriSoftware.Tests;

public class ConnectionStringHelperTests
{
    [Fact]
    public void Deja_intacta_una_cadena_clave_valor()
    {
        const string local = "Host=localhost;Database=nutrisoftware;Username=nutri;Password=x";
        Assert.Equal(local, ConnectionStringHelper.Normalizar(local));
    }

    [Fact]
    public void Traduce_la_url_de_neon_al_formato_de_npgsql()
    {
        var resultado = ConnectionStringHelper.Normalizar(
            "postgresql://usuario:cl%40ve@ep-algo-123.us-east-2.aws.neon.tech/neondb?sslmode=require");

        var cs = new NpgsqlConnectionStringBuilder(resultado);
        Assert.Equal("ep-algo-123.us-east-2.aws.neon.tech", cs.Host);
        Assert.Equal(5432, cs.Port);
        Assert.Equal("usuario", cs.Username);
        Assert.Equal("cl@ve", cs.Password);
        Assert.Equal("neondb", cs.Database);
        Assert.Equal(SslMode.Require, cs.SslMode);
    }

    [Theory]
    [InlineData("?sslmode=disable", SslMode.Disable)]
    [InlineData("?sslmode=verify-full", SslMode.VerifyFull)]
    [InlineData("", SslMode.Require)]
    [InlineData("?sslmode=inventado", SslMode.Require)]
    public void Respeta_el_sslmode_de_la_url(string query, SslMode esperado)
    {
        var resultado = ConnectionStringHelper.Normalizar($"postgres://u:p@db:6543/base{query}");

        var cs = new NpgsqlConnectionStringBuilder(resultado);
        Assert.Equal(esperado, cs.SslMode);
        Assert.Equal(6543, cs.Port);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Falla_con_mensaje_claro_si_no_hay_cadena(string? cadena)
    {
        var ex = Assert.Throws<InvalidOperationException>(() => ConnectionStringHelper.Normalizar(cadena));
        Assert.Contains("DATABASE_URL", ex.Message);
    }
}
