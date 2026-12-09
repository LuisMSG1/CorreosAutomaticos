namespace AutoMailer.Configuracion;

public class ParametrosEjecucion
{
    public bool Debug { get; set; } = false;

    public string RutaZip { get; set; } = "";

    public string RutaDestino { get; set; } = "";

    public DateTime FechaHora { get; } = DateTime.Now;

    public string IdEjecucion { get; } =
        Guid.NewGuid().ToString("N")[..3];
}