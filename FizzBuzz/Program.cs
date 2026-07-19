//Write a public method that accepts a number
//1. access modifer
//2. return type
//3. method name
//4. parameters
//5. scope


class Program
{
    public static void Main(string[] args)
    {
        string FizzBuzz(int number)
        {
            var answer = "";
            //when the number is divisible by 3 return the word fizz
            if (number % 3 == 0)
            {
                answer = "fizz";
            }

            if (number % 5 == 0)
            {
                answer += "buzz"; //answer = answer + "buzz"
            }

            return answer;

//when the number is divisible by 5 return the word buzz

//when the number is divisible by both, return the word fizzbuzz
        }

        FizzBuzz(15);
        Console.WriteLine(FizzBuzz(15));
        FizzBuzz(3);
        Console.WriteLine(FizzBuzz(3));
        FizzBuzz(5);
    }
}