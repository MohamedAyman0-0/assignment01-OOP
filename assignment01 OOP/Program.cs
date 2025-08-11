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
//#region 2.Seasons Enum & Month Range Based on Input
//enum Season
//{
//    Spring,
//    Summer,
//    Autumn,
//    Winter
//}

//class Program
//{
//    static void Main()
//    {
//        Console.Write("Enter a season (Spring, Summer, Autumn, Winter): ");
//        var input = Console.ReadLine();

//        if (Enum.TryParse<Season>(input, true, out var season))
//        {
//            string range = season switch
//            {
//                Season.Spring => "March to May",
//                Season.Summer => "June to August",
//                Season.Autumn => "September to November",
//                Season.Winter => "December to February",
//                _ => "Unknown"
//            };
//            Console.WriteLine($"{season} runs from {range}.");
//        }
//        else
//        {
//            Console.WriteLine("Invalid season name provided.");
//        }
//    }
//}
//#endregion
//#region 3.  Permissions with Flags: Add, Remove, Check
//[Flags]
//enum Permissions
//{
//    None = 0,
//    Read = 1 << 0,    // 1
//    Write = 1 << 1,   // 2
//    Delete = 1 << 2,  // 4
//    Execute = 1 << 3  // 8
//}

//class Program
//{
//    static void Main()
//    {
//        Permissions userPerms = Permissions.None;

//        userPerms |= Permissions.Read | Permissions.Write;
//        Console.WriteLine($"Current permissions: {userPerms}");

//        
//        bool hasWrite = (userPerms & Permissions.Write) == Permissions.Write;
//        Console.WriteLine($"Has Write permission? {hasWrite}");

//       
//        userPerms &= ~Permissions.Read;
//        Console.WriteLine($"After removing Read: {userPerms}");

//       
//        Console.WriteLine($"Has Execute permission? {userPerms.HasFlag(Permissions.Execute)}");
//    }
//}
//#endregion
#region 4. Colors Enum & Checking for Primary Color


enum Colors
{
    Red,
    Green,
    Blue,
    Yellow,
    Black
}

class Program
{
    static void Main()
    {
        Console.Write("Enter a color name: ");
        var input = Console.ReadLine();

        if (Enum.TryParse<Colors>(input, true, out var color))
        {
            bool isPrimary = color == Colors.Red || color == Colors.Green || color == Colors.Blue;
            Console.WriteLine(isPrimary
                ? $"{color} is a primary color."
                : $"{color} is not a primary color.");
        }
        else
        {
            Console.WriteLine("Invalid color name provided.");
        }
    }
}
#endregion