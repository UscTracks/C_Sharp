

////Student stu1 = new Student("Doha");
//////stu1.Name = "Doha";
//////stu1.Age = 30;
//////stu1.Grade = 100;

////stu1.AddBonues(2);
////stu1.GetAllData();


////Student stu2 = new Student("alaa", -25, 89);

//////stu2.Name = "alaa";
//////stu2.Age = -25;
//////stu2.Grade = 89;
////stu2.GetAllData();

////Student stu3 = new Student("Rody", 20);
//////{
//////    //Name = "Rody",
//////    Age = 20,
//////    Grade = 20
//////};

//////stu3.AddBonues();
//////stu3.AddBonues(3);
////stu3.GetAllData();
//////Console.WriteLine(stu3.IsPassed());


////Student.GetStudentCount();

////class Student
////{
////    public Student()
////    {
////        //Name = "Unknown";
////        //StudentCount++;
////    }

////    public Student(string name) : this(name, 0, 0)
////    {

////    }
////    public Student(string name, int age) : this(name, age, 0)
////    {

////    }
////    public Student(string name, int age, double grade)
////    {
////        Name = name;
////        Age = age;
////        Grade = grade;

////        StudentCount++;
////    }

//////data
////    public string Name { get; set; }
////    private int _age;
////    public int Age {
////        get
////        {
////            return _age;
////        }
////        set 
////        {
////            if (value < 0)
////            {
////                Console.WriteLine("not vailed");
////            }
////            else
////            {
////                _age = value;
////            }
////        }

////    }
////    public double Grade { get; set; }
////    public static int StudentCount = 0;

//////methods

////    public void GetAllData()
////    { 
////        Console.WriteLine($"========== STUDENT DATA ========== \n Name: {Name}\n Age: {Age}\n Grade: {Grade}\n Student count: {StudentCount} ");
////    }

////    public void AddBonues(double bonues)
////    {

////        Grade += bonues;
////    }
////    public void AddBonues()
////    {
////        Grade += 1;
////    }

////    public bool IsPassed()
////    {
////        return Grade >= 50; 
////    }

////    public static void GetStudentCount()
////    {
////        Console.WriteLine(StudentCount);
////    }
////}




////=================================================================================

////Calculator cl1 = new Calculator();

//Console.WriteLine(Calculator.Add(4, 6));

//static class Calculator
//{
//    public static int Add(int num1, int num2)
//    {
//        return num1 + num2;
//    }

//    public static int Subtract(int num1, int num2)
//    {
//        return num1 - num2;
//    }

//    public static int Multiply(int num1, int num2)
//    {
//        return num1 * num2;
//    }
//}