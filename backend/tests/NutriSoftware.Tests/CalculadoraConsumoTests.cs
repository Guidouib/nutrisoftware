using NutriSoftware.Application.DTOs.Consumo;
using NutriSoftware.Application.Features.Consumo;
using NutriSoftware.Domain;

namespace NutriSoftware.Tests;

public class CalculadoraConsumoTests
{
    private static ItemConsumoDto Item(string origen, Dictionary<string, decimal?> aporte) =>
        new(Guid.NewGuid(), "Almuerzo", 0, null, "x", 100, origen, [], aporte);

    [Fact]
    public void Aporte_escala_la_composicion_a_los_gramos_declarados()
    {
        var aporte = CalculadoraConsumo.Aporte(
            new() { ["energiaKcal"] = 350m, ["proteinas"] = 12.4m }, gramos: 150);

        Assert.Equal(525m, aporte["energiaKcal"]);
        Assert.Equal(18.6m, aporte["proteinas"]);
    }

    [Fact]
    public void Un_nutriente_sin_dato_queda_null_y_no_cero()
    {
        var aporte = CalculadoraConsumo.Aporte(new() { ["vitaminaC"] = null }, gramos: 200);

        Assert.Null(aporte["vitaminaC"]);
        Assert.Null(aporte["calcio"]); // ausente del diccionario
        Assert.Equal(Nutrientes.Todos.Count, aporte.Count);
    }

    [Fact]
    public void Totalizar_suma_solo_lo_que_tiene_dato_y_cuenta_los_faltantes()
    {
        var totales = CalculadoraConsumo.Totalizar(
        [
            Item("Vegetal", new() { ["energiaKcal"] = 100m, ["vitaminaC"] = 30m }),
            Item("Vegetal", new() { ["energiaKcal"] = 250m, ["vitaminaC"] = null }),
        ]);

        Assert.Equal(350m, totales.Valores["energiaKcal"]);
        Assert.Equal(30m, totales.Valores["vitaminaC"]);
        Assert.Equal(0, totales.ItemsSinDato["energiaKcal"]);
        Assert.Equal(1, totales.ItemsSinDato["vitaminaC"]);
        Assert.Equal(2, totales.TotalItems);
    }

    [Fact]
    public void Reparte_el_hierro_segun_el_origen_del_alimento()
    {
        var totales = CalculadoraConsumo.Totalizar(
        [
            Item("Animal", new() { ["hierro"] = 2.5m }),
            Item("vegetal ", new() { ["hierro"] = 1.2m }),
            Item("Mixto", new() { ["hierro"] = 0.8m }),
            Item("Animal", new() { ["hierro"] = null }),
        ]);

        Assert.Equal(4.5m, totales.Valores["hierro"]);
        Assert.Equal(2.5m, totales.Valores[Nutrientes.HierroHemo]);
        Assert.Equal(1.2m, totales.Valores[Nutrientes.HierroNoHemo]);
        Assert.Equal(0.8m, totales.Valores[Nutrientes.HierroMixto]);
        Assert.Equal(1, totales.ItemsSinDato[Nutrientes.HierroHemo]);
    }
}
