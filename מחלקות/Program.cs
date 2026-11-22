using System;


// 1
static int Max(int a, int b)
{
    if (a > b)
        return a;
    return b;
}

// 2
static bool IsEven(int num)
{
    return num % 2 == 0;
}

// 3
static int SumTo(int n)
{
    int sum = 0;
    for (int i = 1; i <= n; i++)
        sum = sum + i;
    return sum;
}

// 4
static void PrintStars(int n)
{
    for (int i = 0; i < n; i++)
        Console.Write("*");
}

// 5
static int CountDigits(int num)
{
    int count = 0;
    while (num > 0)
    {
        count++;
        num = num / 10;
    }
    return count;
}

// 6
static int SumDigits(int num)
{
    int sum = 0;
    while (num > 0)
    {
        sum = sum + num % 10;
        num = num / 10;
    }
    return sum;
}

// 7
static int Factorial(int n)
{
    int result = 1;
    for (int i = 2; i <= n; i++)
        result = result * i;
    return result;
}

// 8
static int Power(int x, int k)
{
    int result = 1;
    for (int i = 0; i < k; i++)
        result = result * x;
    return result;
}

// 9
static bool IsPrime(int num)
{
    if (num < 2)
        return false;
    for (int i = 2; i * i <= num; i++)
    {
        if (num % i == 0)
            return false;
    }
    return true;
}

// 10
static int CountValue(int[] arr, int x)
{
    int count = 0;
    for (int i = 0; i < arr.Length; i++)
    {
        if (arr[i] == x)
            count++;
    }
    return count;
}

// 11
static int Reverse(int num)
{
    int rev = 0;
    while (num > 0)
    {
        rev = rev * 10 + num % 10;
        num = num / 10;
    }
    return rev;
}

static bool IsPalindrome(int num)
{
    return num == Reverse(num);
}

static bool IsStep(int num)
{
    while (num >= 10)
    {
        int last = num % 10;
        int prev = (num / 10) % 10;
        if (last != prev + 1)
            return false;
        num = num / 10;
    }
    return true;
}

static void TheStep(int n)
{
    for (int i = 10; i <= n; i++)
    {
        if (IsStep(i) == true)
            Console.WriteLine(i);
    }
}







Student s1 = new Student();
s1.name = "Dana";
s1.grade = 95;

Student s2 = new Student();
s2.name = "Yossi";
s2.grade = 82;

Console.WriteLine(s1.name);
Console.WriteLine(s1.grade);
Console.WriteLine(s2.name);
Console.WriteLine(s2.grade);

class Student
{
    public string name;
    public int grade;
}