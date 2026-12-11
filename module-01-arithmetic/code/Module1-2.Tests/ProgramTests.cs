using Module1_2;
using Xunit;

namespace Module1_2.Tests;

[Collection("Console tests")]
public class ProgramTests
{
    [Fact]
    public void AcceptsNormalIntegerInput()
    {
        var output = RunProgram("42");

        Assert.Equal($"Please enter a number> You entered 42.{Environment.NewLine}", output);
    }

    [Fact]
    public void RejectsTextAndAcceptsFollowingInteger()
    {
        var output = RunProgram($"hello{Environment.NewLine}-7");

        Assert.Equal(
            $"Please enter a number> Please enter a number> You entered -7.{Environment.NewLine}",
            output);
    }

    [Fact]
    public void RejectsOutOfRangeIntegerAndAcceptsMinimumInteger()
    {
        var output = RunProgram($"2147483648{Environment.NewLine}-2147483648");

        Assert.Equal(
            $"Please enter a number> Please enter a number> You entered -2147483648.{Environment.NewLine}",
            output);
    }

    private static string RunProgram(string input)
    {
        var originalInput = Console.In;
        var originalOutput = Console.Out;
        using var inputReader = new StringReader(input);
        using var outputWriter = new StringWriter();

        try
        {
            Console.SetIn(inputReader);
            Console.SetOut(outputWriter);

            Program.Main([]);

            return outputWriter.ToString();
        }
        finally
        {
            Console.SetIn(originalInput);
            Console.SetOut(originalOutput);
        }
    }
}

[CollectionDefinition("Console tests", DisableParallelization = true)]
public class ConsoleTestCollection
{
}
