namespace CalendarManagement.Application.DTOs;

// Det nya tillfälliga lösenordet. Skickas EN gång – sparas aldrig i klartext.
public record ResetPasswordResult(string TemporaryPassword);
