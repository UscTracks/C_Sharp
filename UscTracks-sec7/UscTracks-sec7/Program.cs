
using UscTracks_sec7;

Student Su1 = new Student("Doha", 30, 100);
Student Su4 = new Student("Doha",  100);
//Su1.Name = " doha";
//Su1.Age = 30;
//Su1.Grades = 100;

//Student Su2 = new Student();
//Su2.Name = " Rody";
//Su2.Age = -20;
//Su2.Grades = 90;



Student Su3 = new Student()
{
    Age = 25,
    Grades = 20
};

Su3.AddBonues();

Su3.AddBonues(5);

Su3.AddBonues(3);

Console.WriteLine(Su3.IsPassed());

Su3.GetAllInfo();

