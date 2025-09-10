//Odd or even

int a = 10;

int result = 10 % 2;

//Console.WriteLine(result);

//if (result == 0)
//{
//    Console.WriteLine($"{a} is even number");

//}
//else
//{
//    Console.WriteLine($"{a} is odd number");
//}
    
switch (result)
{
    case 0:
        Console.WriteLine($"{a} is even number");
        break;
    case 1:
        Console.WriteLine($"{a} is odd number");
        break;

    default:
        Console.WriteLine("Invalid value");
        break;
}