
namespace UscTracks_sec7
{
    public class Student
    {
        public Student()
        {
            Name = "UnKnown";
            Console.WriteLine("hello: ");
        }
        public Student(string name, int age)
        {
            Name = name;
            Age = age;
         
        }
        public Student(string name, int age, double grades)
        {
            Name = name;
            Age = age;
            Grades = grades;
        }
        public string Name { get; set; }
        private int _age;
        public int Age {
            get
            {
                return _age;
            }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("invailed age");
                }   
                else
                {
                    _age = value;
                }
                   
            }
        }
        public double Grades { get; set; }


        //public void GetAge()
        //{
        //    Console.WriteLine($"Age: {Age}");
        //}
        //public int SetAge(int age)
        //{
        //    Age = age;
        //    return age;
        //}

        //public void sdsk(string name)
        //{
        //    if (name.Length >= 3)
        //        Console.WriteLine("vailed");

        //    Name = name;
        //}


        public void GetAllInfo()
        {
            Console.WriteLine($"================== \n Name: {Name}\n Age: {Age}\n Grades: {Grades}");
        }
        public void AddBonues()
        {
            Grades += 1;

        }
        public void AddBonues(int bonues)
        {
            int x = 0; 
            Grades += bonues;


            x = 9; 
        }
     

        public bool IsPassed()
        {

            return (Grades >= 50);
        }
    }


}
