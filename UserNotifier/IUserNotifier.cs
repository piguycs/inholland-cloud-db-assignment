namespace UserNotifier;

public interface IUserNotifier
{
    void SendApproveHouseEmail(string to, string houseAddress, Guid applicationId);
}