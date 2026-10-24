namespace UserNotifier;

public interface IUserNotifier
{
    void SendEmail(string address, string subject, string body);
}