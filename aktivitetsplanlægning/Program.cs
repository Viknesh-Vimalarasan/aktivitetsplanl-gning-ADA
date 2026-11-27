using System;
using System.IO;
using System.Collections;
using System.Globalization;




// Read the variable from the data.txt. 

ArrayList tabel = new ArrayList();
string[] lines = File.ReadAllLines("data.txt");

foreach(string line in lines)
{
    string [] parts =  line.Split(';');

    int eventNumber = int.Parse(parts[0]);
    string taskName = parts[1];
    int taskDuration = int.Parse(parts[2]);

    Aktivitet aktivitet = new Aktivitet(
        eventNumber,
        taskName,
        taskDuration
    );

    tabel.Add(aktivitet);
}

// calculate the count and average 

int totalDuration = 0;

foreach (Aktivitet aktivitet in tabel)
{
    totalDuration += aktivitet.Getduration();
}

double averageDuration = tabel.Count > 0
    ? (double)totalDuration / tabel.Count
    : 0;

Console.WriteLine($"Antal aktiviteter: {tabel.Count}");
Console.WriteLine("Gennemsnitlig varighed: " + averageDuration.ToString("0.0", CultureInfo.GetCultureInfo("da-DK")) + " dage");




/* ====== "Longest" remmebers the longest activity in the currenct event, when the event number changes, the duration and task name are added to the result. */ 


// Variable declaration
int criticalDuration = 0;
string criticalPath = "";

Aktivitet? longest = null;

foreach (Aktivitet aktivitet in tabel)
{
    if (longest != null && 
        aktivitet.Getevent1() != longest.Getevent1())
    {
        criticalDuration += longest.Getduration();
        
        if (criticalPath.Length > 0)
        {
            criticalPath += " , ";
        }
        criticalPath += longest.Gettask();
        longest = null;
    }
    
    if (longest == null ||
        aktivitet.Getduration() > longest.Getduration())
    {
        longest = aktivitet;
    }

}

/* ==== This final if statement handels the last event, because we still need a trigger to step inside the loop. ==== */ 

    if (longest != null)
{
    criticalDuration += longest.Getduration();

    if (criticalPath.Length > 0)
    {
        criticalPath += ", ";
    }

    criticalPath += longest.Gettask();
}

Console.WriteLine($"Den kritiske vejs varighed: {criticalDuration} dage");
Console.WriteLine($"Den kritiske vej: {criticalPath}");







//Console.WriteLine(Aktivitet.Getduration()