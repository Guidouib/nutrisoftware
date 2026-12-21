using NutriSoftware.Application.Common;

namespace NutriSoftware.Tests;

public class PoliticaContrasenaTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Rechaza_contrasena_vacia(string? contrasena) =>
        Assert.Equal("La contraseña es obligatoria.", PoliticaContrasena.Validar(contrasena));

    [Theory]
    [InlineData("Ab1", "al menos 8 caracteres")]
    [InlineData("abcdefg1", "una mayúscula")]
    [InlineData("Abcdefgh", "un número")]
    public void Explica_que_le_falta(string contrasena, string motivo) =>
        Assert.Contains(motivo, PoliticaContrasena.Validar(contrasena));

    [Fact]
    public void Acepta_contrasena_que_cumple_todo() =>
        Assert.Null(PoliticaContrasena.Validar("Nutri2026"));
}
