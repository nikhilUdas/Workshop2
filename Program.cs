class Circle
{
    public const double PI = 3.14;
}

class Program
{
    static void Main(string[] args)
    {
        //Task 1\
        string userName = "Nikhil Udas";
        int luckyNumber = 7;
        Console.WriteLine("Hello " + userName + " your lucky number is " + luckyNumber + ".");

        //Task 2
        
        double radius = 5;
        double area = Circle.PI * radius * radius;
        double perimeter = 2 * Circle.PI * radius;
        Console.WriteLine("The perimeter of a circle with radius " + radius + " is " + perimeter + ".");
        Console.WriteLine("The area of a circle with radius " + radius + " is " + area + ".");
        
        //Task 3
        byte b = 10;
        short s = 1000;
        int i = 50000;
        long l = 10000000000;
        float f = 3.14f;
        double d = 3.14159;
        decimal dec = 10.123456m;
        char ch = 'A';
        bool flag = true;

        string intToString = i.ToString();
        double stringToDouble = Convert.ToDouble(3.14);

        Console.WriteLine("Byte: " + b);
        Console.WriteLine("Short: " + s);
        Console.WriteLine("Int: " + i);
        Console.WriteLine("Long: " + l);
        Console.WriteLine("float: " + f);
        Console.WriteLine("double: " + d);
        Console.WriteLine("decimal: " + dec);
        Console.WriteLine("char: " + ch);
        Console.WriteLine("bool: " + flag);
        Console.WriteLine("convert int to string: " + intToString);
        Console.WriteLine("convert string to double: " + stringToDouble);

        //Task 4
        int[] favNumbers = {5, 6, 7, 8, 9};
        Array.Sort(favNumbers);
        Array.Reverse(favNumbers);

        Console.WriteLine("Array elements:");
        for (int x = 0; x < favNumbers.Length; x++)
        {
            Console.WriteLine(favNumbers[x]);
        }

        int index = Array.IndexOf(favNumbers, 7);
        Console.WriteLine("Index of 7 is: " + index);

        //Task 5
        DateTime birthDate = new DateTime(2004, 06, 10);
        DateTime now = DateTime.Now;
        TimeSpan ageSpan = now - birthDate;
        int age = (int)(ageSpan.Days / 365);

        Console.WriteLine("Birthdate: " + birthDate);
        Console.WriteLine("Current Date: " + now);
        Console.WriteLine("Age: " + age);

        DateTime plusTenDays = birthDate.AddDays(10);
        Console.WriteLine("Birthdate + 10 days: " + plusTenDays);

        //Task 6
        List<string> fruits = new List<string>() { "Apple", "Mango", "Orange" };
        fruits.Add("Banana");
        fruits.Remove("Apple");

        Console.WriteLine("Fruits List:");
        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }

        Dictionary<int, string> fruitDict = new Dictionary<int, string>();
        fruitDict.Add(1, "Mango");
        fruitDict.Add(2, "Banana");
        fruitDict.Add(3, "Orange");
        fruitDict.Add(4, "Grapes");

        Console.WriteLine("\nFruit Dictionary:");
        foreach (var item in fruitDict)
        {
            Console.WriteLine($"Key: {item.Key}, Value: {item.Value}");
        }
    }
}