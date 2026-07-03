using System;

public class NotificationService
{
    private IEmailService emailService; // Esto significa, guardare cualquier objeto que pertenezca a la interfaz de IEmailservice.

    public NotificationService(IEmailService emailService) // Constructor: Cuando me creen deben entregarme un servicio de Email
    {
        this.emailService = emailService;
    }

    public void Notificar()
    {
        emailService.Enviar("Hola desde NotificationService"); // Aqui ocurre la magia, cada servicio que llame a este metood podrá ser ejecutado.
    }
}
