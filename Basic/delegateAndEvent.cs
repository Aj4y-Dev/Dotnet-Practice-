using System;

delegate void AlarmHandler(string location);

class Alarm
{
    public event AlarmHandler? OnAlarmTriggered;

    public void Trigger(string location)
    {
        Console.WriteLine("Alarm triggered!");

        OnAlarmTriggered?.Invoke(location);
    }
}

class Logger
{
    public void LogAlarm(string location)
    {
        Console.WriteLine($"[LOG] Alarm at {location} recorded.");
    }
}

class NotificationService
{
    public void SendNotification(string location)
    {
        Console.WriteLine($"[NOTIFY] Sending SMS: Intrusion detected at {location}!");
    }
}

class Program
{
    static void Main()
    {
        Alarm alarm = new Alarm();

        Logger logger = new Logger();

        NotificationService notifier = new NotificationService();

        alarm.OnAlarmTriggered += logger.LogAlarm;

        alarm.OnAlarmTriggered += notifier.SendNotification;

        alarm.Trigger("Main Gate");
    }
}