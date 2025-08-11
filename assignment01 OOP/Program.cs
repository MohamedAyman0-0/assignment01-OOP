using System;
#region 1. WeekDays Enum & Printing All Days
enum WeekDays
{
    Monday,
    Tuesday,
    Wednesday,
    Thursday,
    Friday,
    Saturday,
    Sunday
}

class Program
{
    static void Main()
    {
        foreach (var day in Enum.GetNames(typeof(WeekDays)))
        {
            Console.WriteLine(day);
        }
    }

}
#endregion