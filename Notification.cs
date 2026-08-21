using System;

abstract class Notification
{
    public abstract void SendNotification();
}

class EmailNotification : Notification
{
    public override void SendNotification()
    {
        Console.WriteLine("Email notification sent successfully.");
    }
}

sealed class ImportantEmailNotification : EmailNotification
{
    public void SendImportantNotification()
    {
        Console.WriteLine(
            "Important email notification sent successfully.");
    }
}

class Noti
{
    static void Main(String[] args)
    {
        EmailNotification email =
            new EmailNotification();

        email.SendNotification();

        ImportantEmailNotification importantEmail =
            new ImportantEmailNotification();

        importantEmail.SendNotification();
        importantEmail.SendImportantNotification();
    }
}