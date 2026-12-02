//using Stuff;


////doctors doc;
////doc.pay = 10;

//public struct point
//{
//    int x ;
//    int y ;

//    void check()
//    {
//        Console.WriteLine("checked");
//    }
//}
//Array day = {"sunday", "monday", "tuesday", "wednesday", "thursday", "friday", "saturday"};

days today = days.thursday;

//Console.WriteLine((int)today);

switch (today)
{
    case days.monday:
        Console.WriteLine("monday");
        break;
}

//if (today == 2)

if (today == days.monday)
{
    Console.WriteLine("monday");
}

days s = (days)3;
days x = (days)2;


Console.WriteLine(s + "\n: " + x);
enum days
{
    sunday = 2,
    monday =5,
    tuesday = 7,
    wednesday = 8,
    thursday = 9,
    friday = 10,
    saturday = 11
}

//enum statues
//{
//    pending ,
//    approved,
//    rejected
//}


//string day ="s";    // S
//day.ToLower();    //d

//switch (day)
//{
//    case "s":
//        Console.WriteLine("saturday");
//        break;
//}
