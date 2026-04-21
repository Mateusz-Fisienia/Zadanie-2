using System;
using System.Collections.Generic;

public class Activity {
    public string Name { get; set; }
    public string Time { get; set; }
}

public class Destination {
    public string City { get; set; }
    public List<Activity> Activities = new List<Activity>();

    public void AddActivity(string name, string time) {
        Activities.Add(new Activity { Name = name, Time = time });
    }
}

public class Trip {
    public string Name { get; set; }
    public List<Destination> Destinations = new List<Destination>();
}

class Program {
    static void Main() {
        Trip myTrip = new Trip { Name = "Wypad do Alanyi 2026" };

        Destination alanya = new Destination { City = "Alanya" };
        alanya.AddActivity("Plaża Kleopatry", "09:00");
        alanya.AddActivity("Zamek w Alanyi", "15:00");
        myTrip.Destinations.Add(alanya);

        Console.WriteLine($"Plan wycieczki: {myTrip.Name}");
        foreach (var dest in myTrip.Destinations) {
            Console.WriteLine($"Miejsce: {dest.City}");
            foreach (var act in dest.Activities) {
                Console.WriteLine($" - {act.Time}: {act.Name}");
            }
        }
    }
}
