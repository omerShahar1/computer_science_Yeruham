//using System;

//// Question 1 + 2: Dog
//class Dog
//{
//    public string name;
//    public int age;

//    // Question 1 uses this empty constructor and sets the fields by hand
//    public Dog()
//    {
//    }

//    // Question 2: constructor that receives name and age
//    public Dog(string name, int age)
//    {
//        this.name = name;
//        this.age = age;
//    }
//}

//// Question 3: Student with IsPassing
//class Student
//{
//    public string name;
//    public int grade;

//    public Student(string name, int grade)
//    {
//        this.name = name;
//        this.grade = grade;
//    }

//    public bool IsPassing()
//    {
//        return grade >= 56;
//    }
//}

//// Question 4: Rectangle
//class Rectangle
//{
//    public int width;
//    public int height;

//    public Rectangle(int width, int height)
//    {
//        this.width = width;
//        this.height = height;
//    }

//    public int Area()
//    {
//        return width * height;
//    }

//    public int Perimeter()
//    {
//        return 2 * (width + height);
//    }
//}

//// Question 5: Counter
//class Counter
//{
//    public int count;

//    public Counter()
//    {
//        count = 0;
//    }

//    public void Increment()
//    {
//        count++;
//    }

//    public void Reset()
//    {
//        count = 0;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        // Question 1
//        Dog d1 = new Dog();
//        d1.name = "Rex";
//        d1.age = 3;
//        Console.WriteLine(d1.name + ", " + d1.age);

//        // Question 2
//        Dog d2 = new Dog("Luna", 5);
//        Console.WriteLine(d2.name + ", " + d2.age);

//        // Question 3
//        Student s = new Student("Dana", 60);
//        Console.WriteLine(s.IsPassing());

//        // Question 4
//        Rectangle r = new Rectangle(4, 6);
//        Console.WriteLine(r.Area());
//        Console.WriteLine(r.Perimeter());

//        // Question 5
//        Counter c = new Counter();
//        c.Increment();
//        c.Increment();
//        Console.WriteLine(c.count);
//        c.Reset();
//        Console.WriteLine(c.count);

//        // Question 6
//        Student[] students = new Student[3];
//        students[0] = new Student("Dana", 95);
//        students[1] = new Student("Yossi", 82);
//        students[2] = new Student("Noa", 100);

//        int max = students[0].grade;
//        for (int i = 1; i < students.Length; i++)
//        {
//            if (students[i].grade > max)
//            {
//                max = students[i].grade;
//            }
//        }
//        Console.WriteLine("Highest grade: " + max);
//    }
//}
