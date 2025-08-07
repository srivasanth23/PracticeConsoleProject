using PracticeConsoleProject;

//NewMethod();

static void NewMethod()
{
    Console.Write("Enter Your Name: ");

    // Variable declaration
    string UserName = Console.ReadLine();
    Console.WriteLine("Input: " + UserName);

    Console.Write("Enter Your Age: ");
    int number = Convert.ToInt32(Console.ReadLine()); // Type casting (string to int)
    Console.WriteLine($"Number: {number}, Input String: {UserName}"); // variable intercorpration
}

//CalculatorFunction();

static void CalculatorFunction()
{
    Calculator calculator = new Calculator();
    Console.WriteLine("Enter the first Number");
    int FirstNum = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Enter the second Number");
    int SecondNum = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine("Choose an operation: +, * ");
    string operation = Console.ReadLine();
    int result = 0;

    switch (operation)
    {
        case "+":
            result = calculator.Add(FirstNum, SecondNum);
            break;
        case "*":
            result = calculator.Multiply(SecondNum, FirstNum);
            break;
        default:
            Console.WriteLine("Enter valid operator");
            break;
    }

    Console.WriteLine("Calculator output: " + result);
}

//LoopMethods();

static void LoopMethods()
{
    Loops loops = new Loops();
    Console.Write("Enter nth value: ");
    int nthNumber = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine("While Loop started: ");
    loops.WhileLoop(nthNumber);
    Console.WriteLine("For Loop started: ");
    loops.ForLoop(nthNumber);

    // ForEach Example
    string[] cars = { "Volvo", "BMW", "Ford", "Mazda" };
    Console.WriteLine("ForEach Loop started: ");
    foreach (string i in cars)
    {
        Console.WriteLine(i);
    }
}

StudentData();

static void StudentData()
{
    int[] marks = new int[6];
    for (int i = 1; i < 6; i++)
    {
        Console.Write($"{i} Subject marks : ");
        marks[i] = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine();
    }
    StudentMarkSheet studentMarks = new StudentMarkSheet();
    Console.WriteLine($"Total marks: {studentMarks.TotalMarks(marks)} and Average Marks : {studentMarks.AverageMarks(marks)}");
}