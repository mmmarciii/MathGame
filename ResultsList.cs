
namespace MathGame;

public class ResultsList
{
    public string? Operation { get; set; }
    public int Number1 { get; set; }
    public int Number2 { get; set; }

    public int Result { get; set; }
    public int UserResult { get; set; }

    public ResultsList(string operation, int number1, int number2, int result, int userResult)
    {
        Operation = operation;
        Number1 = number1;
        Number2 = number2;
        Result = result;
        UserResult = userResult;
    }
}