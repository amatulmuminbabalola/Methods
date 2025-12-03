// ASSIGNMENT 1( CREATE A SIMPLE CALCULATOR USING METHOD)

{

 static double calculate(double x, double y, char op)
 {
  switch (op)


      {
        case'+': return x + y;
            
        case'-': return x - y;

        case'*': return x * y;

        case'/': return y !=0 ? x / y : 0;

        default: return 0;
      }

  }
    char again;

    do
    {
        double x, y;
        char op;

        Console.Write("Enter First number: ");
        while(!double.TryParse(Console.ReadLine(), out x))
        Console.Write("Wrong input! Enter an integer: ");

        Console.Write("Enter an operator (+, -, *, /): ");
        while(!char.TryParse(Console.ReadLine(),out op))
        Console.Write("Wrong operator!Pls enter a correct operator: ");

        Console.Write("Enter second number: ");
        while(!double.TryParse(Console.ReadLine(),out y))
        Console.Write("Wrong input!Enter an integer number: ");

        double result = calculate(x, y, op);
        if(op == '/' && y == 0)
        Console.WriteLine("Cannot divide by zero!");
        
        else
        {
            Console.WriteLine($"Result: {x} {op} {y} = {result}");
        }
    
         Console.Write("Do u still want to calculate? (y/n): ");
        again = char.Parse(Console.ReadLine()!.ToLower());
    }
         while( again == 'y');

    Console.WriteLine("Goodbye! Thanks fo using our calculator ");
}
