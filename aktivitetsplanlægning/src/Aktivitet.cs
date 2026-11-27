using System; 


public class Aktivitet
{
    private int event1;
    private string task;
    private int duration;

    public Aktivitet (int AktivitetEvent, string AktivitetTask, int Aktivitetduration)
    {
        event1 = AktivitetEvent;
        task = AktivitetTask;
        duration = Aktivitetduration;
    }


    public string Gettask()
    {
        return task;
    }
    
    public int Getduration()
    {
        return duration;
    }
    public int Getevent1()
    {
        return event1;
    }

    
}
