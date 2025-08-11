using System;
//#region 1. WeekDays Enum & Printing All Days
//enum WeekDays
//{
//    Monday,
//    Tuesday,
//    Wednesday,
//    Thursday,
//    Friday,
//    Saturday,
//    Sunday
//}

//class Program
//{
//    static void Main()
//    {
//        foreach (var day in Enum.GetNames(typeof(WeekDays)))
//        {
//            Console.WriteLine(day);
//        }
//    }
//}
//#endregion
#region 2.Seasons Enum & Month Range Based on Input
enum Season
{
    Spring,
    Summer,
    Autumn,
    Winter
}

class Program
{
    static void Main()
    {
        Console.Write("Enter a season (Spring, Summer, Autumn, Winter): ");
        var input = Console.ReadLine();

        if (Enum.TryParse<Season>(input, true, out var season))
        {
            string range = season switch
            {
                Season.Spring => "March to May",
                Season.Summer => "June to August",
                Season.Autumn => "September to November",
                Season.Winter => "December to February",
                _ => "Unknown"
            };
            Console.WriteLine($"{season} runs from {range}.");
        }
        else
        {
            Console.WriteLine("Invalid season name provided.");
        }
    }
}
#endregion
#region
#endregion
#region
#endregion