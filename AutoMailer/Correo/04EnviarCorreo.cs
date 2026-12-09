using System.Net.Sockets;
using AutoMailer.Configuracion;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace AutoMailer.Correo;

public sealed class EnviarCorreo
{
    public async Task<bool> EnviarAsync(
        ConfiguracionUsuario configuracion,
        string carpetaDocumentos,
        DateTime fecha,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(configuracion);

        string? usuario = Environment.GetEnvironmentVariable("AUTOMAILER_GMAIL_USER");
        string? contrasenaAplicacion = Environment.GetEnvironmentVariable("AUTOMAILER_GMAIL_APP_PASSWORD");
        if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(contrasenaAplicacion))
        {
            Console.WriteLine("Configura AUTOMAILER_GMAIL_USER y AUTOMAILER_GMAIL_APP_PASSWORD para enviar correo.");
            return false;
        }

        if (!Directory.Exists(carpetaDocumentos))
        {
            Console.WriteLine($"No existe la carpeta de documentos: {carpetaDocumentos}");
            return false;
        }

        string[] archivosAdjuntos = Directory.GetFiles(carpetaDocumentos, "*", SearchOption.AllDirectories)
            .Where(ruta => string.Equals(Path.GetExtension(ruta), ".pdf", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(Path.GetExtension(ruta), ".xml", StringComparison.OrdinalIgnoreCase))
            .OrderBy(ruta => ruta, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (archivosAdjuntos.Length == 0)
        {
            Console.WriteLine("No hay archivos PDF o XML para adjuntar.");
            return false;
        }

        try
        {
            var remitente = MailboxAddress.Parse(usuario);
            var mensaje = new MimeMessage();
            mensaje.From.Add(new MailboxAddress(
                $"{configuracion.Nombre} {configuracion.Apellido}".Trim(),
                remitente.Address));
            AgregarDestinatarios(mensaje.To, configuracion.Destinatarios);
            AgregarDestinatarios(mensaje.Cc, configuracion.CC);
            AgregarDestinatarios(mensaje.Bcc, configuracion.CCO);

            if (mensaje.To.Count == 0 && mensaje.Cc.Count == 0 && mensaje.Bcc.Count == 0)
            {
                Console.WriteLine("La configuracion no contiene destinatarios validos.");
                return false;
            }

            string asunto = AplicarFormatoFactura(configuracion.FormatoFactura, configuracion, fecha);
            mensaje.Subject = asunto;
            var cuerpo = new BodyBuilder
            {
                TextBody = $"{asunto}\n\nAdjunto los archivos renombrados.\n\nSaludos,\n{configuracion.Nombre} {configuracion.Apellido}".Trim()
            };

            foreach (string archivo in archivosAdjuntos)
                cuerpo.Attachments.Add(archivo);

            mensaje.Body = cuerpo.ToMessageBody();

            using SmtpClient cliente = await ConectarAsync(cancellationToken);
            await cliente.AuthenticateAsync(remitente.Address, contrasenaAplicacion, cancellationToken);
            await cliente.SendAsync(FormatOptions.Default, new SmtpSendRequest(mensaje), cancellationToken);
            await cliente.DisconnectAsync(true, cancellationToken);

            Console.WriteLine($"Correo enviado con {archivosAdjuntos.Length} archivo(s).");
            return true;
        }
        catch (Exception ex) when (ex is FormatException
                                   or SmtpCommandException
                                   or SmtpProtocolException
                                   or MailKit.Security.AuthenticationException
                                   or IOException
                                   or SocketException)
        {
            Console.WriteLine($"No se pudo enviar el correo: {ex.Message}");
            return false;
        }
    }

    private static string AplicarFormatoFactura(
        string formato,
        ConfiguracionUsuario configuracion,
        DateTime fecha)
    {
        string mes = fecha.ToString("MMMM", System.Globalization.CultureInfo.GetCultureInfo("es-MX"));
        return formato
            .Replace("{Nombre}", configuracion.Nombre, StringComparison.OrdinalIgnoreCase)
            .Replace("{Apellido}", configuracion.Apellido, StringComparison.OrdinalIgnoreCase)
            .Replace("{Mes}", mes, StringComparison.OrdinalIgnoreCase)
            .Replace("{Anio}", fecha.Year.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    private static async Task<SmtpClient> ConectarAsync(CancellationToken cancellationToken)
    {
        var cliente = new SmtpClient();
        try
        {
            await cliente.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls, cancellationToken);
            return cliente;
        }
        catch (Exception ex) when (ex is IOException or SocketException)
        {
            cliente.Dispose();
            var alternativa = new SmtpClient();
            try
            {
                await alternativa.ConnectAsync("smtp.gmail.com", 465, SecureSocketOptions.SslOnConnect, cancellationToken);
                return alternativa;
            }
            catch
            {
                alternativa.Dispose();
                throw;
            }
        }
    }

    private static void AgregarDestinatarios(InternetAddressList lista, IEnumerable<string>? direcciones)
    {
        if (direcciones is null)
            return;

        foreach (string direccion in direcciones)
        {
            if (!string.IsNullOrWhiteSpace(direccion))
                lista.Add(MailboxAddress.Parse(direccion.Trim()));
        }
    }
}
