using System.Text.Json.Serialization;

namespace AutoMailer.Configuracion;

public class ConfiguracionUsuario
{
    public string Nombre { get; set; } = "";

    public string Apellido { get; set; } = "";

    public string[] Destinatarios { get; set; } = [];

    public string[] CC { get; set; } = [];

    public string[] CCO { get; set; } = [];
     public string FormatoFactura { get; set; } =
        "FACTURA {Apellido} {Nombre} {Mes} {Anio}";

    [JsonPropertyName("FormatoComplemento")]
    public string ComplementoPago { get; set; } =
        "COMPLEMENTO DE PAGO {Apellido} {Nombre} {Mes} {Anio}";
}
