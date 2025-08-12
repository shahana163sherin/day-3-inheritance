namespace day_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
           // This is a simple program to demonstrate inheritance in C#
            Dog dogobj = new Dog();
            dogobj.Name = "Doggy";
            dogobj.Age = 5;
            dogobj.hi = "Hello from dog";
            Console.WriteLine(dogobj.hi);
            dogobj.Speak();//animal method
            dogobj.good();//dog method


            Student std = new Student();
            std.name = "shahana";
            std.id = 1;
            std.Age = 0;
            std.display();

        }
        class Animal
        {
            public string Name;
            public int Age;
            public void Speak()
            {
                Console.WriteLine("Animal");
                Console.WriteLine($"{Name}");

            }
        }
        class Dog : Animal
        {
            public string hi;
            public void good()
            {
                Console.WriteLine("Good from dog");
                Console.WriteLine($"{Name}");

            }
        }


        //encapsulation
        class Student
        {
            private int Id;
            private string Name;
            private int age;
            public void display()
            {
                Console.WriteLine($"Id: {Id}, Name: {Name}, Age: {age}");
            }
            public int id
            {
                get { return Id; }
                set { Id = value; }

            }
            public string name
            {
                get { return Name; }
                set { Name = value; }

            }
            public int Age
            {
                get { return age; }
                set
                {
                    if (value > 7)
                    {
                        age = value;
                    }
                    else
                    {
                        Console.WriteLine("Age must be greater than 7");
                    }
                }
            }

        }
    }

}
