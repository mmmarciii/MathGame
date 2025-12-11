using System.Collections;
using System.Runtime.InteropServices;
using MathGame;
using System.Diagnostics;


// Start the game       false = alreadyPlayed
gameStart(false);


// Start the game providing an option with play or no.
void gameStart(bool alreadyPlayed)
{
    if (alreadyPlayed)
    {
        Console.WriteLine("Do you want to play again a Mathgame? Y/N");
    }
    else
    {
        Console.WriteLine("Do you want to play a Mathgame? Y/N");
    }
    // Read the user input and handle if it is null
    string userInput;
    do
    {
        string? checkUserInputNull = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(checkUserInputNull))
        {
            userInput = checkUserInputNull;
            break;
        }
        Console.WriteLine("Please give 'Y' if yes 'N' if no.");
    } while (true);

    // Check the user input what's next
    switch (userInput!.ToUpper())
    {
        case "Y":
            gamePlay(); // Start the game
            break;
        case "N":
            Console.WriteLine("Thank you, maybe next time! Goodbye!");
            return;
        default:
            Console.WriteLine("I don't undesrtand let's try it again.");
            gameStart(false);
            break;
    }

}

// The whole game play
void gamePlay()
{
    Random rnd = new Random(); // Declare random
    var operations = new List<string> { "+", "-", "*", "/" }; //Declare a list about the available operations

    List<ResultsList> results = new List<ResultsList>();

    Stopwatch stopwatch = new Stopwatch();
    stopwatch.Start(); // Start stopwatch

    int i = 1;
    int points = 0;
    while (i < 6)
    {
        // Generating the operations from list with random
        int index = rnd.Next(operations.Count);
        var operation = operations[index];

        // Generating two random numbers
        int num1 = rnd.Next(1, 101);
        int num2 = rnd.Next(1, 101);

        // Just modify the numbers when num1 is devided with num2 it must result a positive whole number!!
        if (operation == "/")
        {
            num2 = rnd.Next(2, 11);
            int quotient = rnd.Next(1, 11);
            num1 = num2 * quotient; // num1 = 10*10 (maximum)
        }

        // switch btwn the operations
        var result = 0;
        switch (operation)
        {
            case "+":
                result = num1 + num2;
                break;
            case "-":
                result = num1 - num2;
                break;
            case "*":
                result = num1 * num2;
                break;
            case "/":
                result = num1 / num2;
                break;
            default:
                return;
        }

        // Write the questions
        Console.WriteLine($"{i}. What's the result of: {num1} {operation} {num2}?");
        // Validate user input    
        int userResult;
        while (!int.TryParse(Console.ReadLine(), out userResult))
        {
            Console.WriteLine("Please enter a valid number for your answer.");
            Console.Write($"{i}. What's the result of: {num1} {operation} {num2}? ");
        }
        // Check if user answer is correct and give points
        if (userResult == result)
        {
            points++;
            Console.WriteLine($"Good Solution! {points}/{i}");
        }
        else
        {
            Console.WriteLine($"Wrong answer! {points}/{i}");
        }

        // Put the math operation in to a list with user answer and correct result
        results.Add(new ResultsList(operation, num1, num2, result, userResult));
        i++;
    }
    stopwatch.Stop(); //Stop stopwatch

    // Write out the math operations list, results and collected points
    Console.WriteLine($"Your final result: {points} of 5. Congrat!");

    Console.WriteLine("Here are the questions with the correct answer: ");
    var srNum = 1;
    foreach (var res in results)
    {
        Console.WriteLine($"{srNum}. {res.Number1} {res.Operation} {res.Number2} = {res.Result} \t\t\t Your answer: {res.UserResult}");
        srNum++;
    }
    // Write out the elapsed time
    TimeSpan ts = stopwatch.Elapsed;
    string elapsedTime = String.Format("{0:00}:{1:00}.{2:000}",
        ts.Minutes, ts.Seconds, ts.Milliseconds);

    Console.WriteLine($"Total time taken: {elapsedTime}");

    // Start again the game         true = alreadyPlayed
    gameStart(true);
}