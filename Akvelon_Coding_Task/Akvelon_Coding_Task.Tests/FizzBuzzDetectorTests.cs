using Akvelon_Coding_Task;
using Microsoft.VisualStudio.TestPlatform.Utilities;
using Xunit;

namespace Akvelon_Coding_Task.Tests;

public class FizzBuzzDetectorTests
{
    [Fact]
    public void GetOverlappings_ThirdWord_ReplacedWithFizz()
    {
        string input = "one two three";

        Output output = FizzBuzzDetector.getOverlappings(input);

        Assert.Equal("one two Fizz", output.Result);
        Assert.Equal(1, output.Count);
    }

    [Fact]
    public void GetOverlappings_FifthWord_ReplacedWithBuzz()
    {
        string input = "one two three four five";

        Output output = FizzBuzzDetector.getOverlappings(input);

        Assert.Equal("one two Fizz four Buzz", output.Result);
        Assert.Equal(2, output.Count);
    }

    [Fact]
    public void GetOverlappings_FifteenthWord_ReplacedWithFizzBuzz()
    {
        string input = "a b c d e f g h i j k l m n o";

        Output output = FizzBuzzDetector.getOverlappings(input);

        Assert.Equal(
            "a b Fizz d Buzz Fizz g h Fizz Buzz k Fizz m n FizzBuzz",
            output.Result);

        Assert.Equal(7, output.Count);
    }

    [Fact]
    public void GetOverlappings_OfficialExample_ReturnsExpectedOutput()
    {
        string input =
            "Mary had a little lamb\n" +
            "Little lamb, little lamb\n" +
            "Mary had a little lamb\n" +
            "It's fleece was white as snow";

        string expected =
            "Mary had Fizz little Buzz\n" +
            "Fizz lamb, little Fizz\n" +
            "Buzz had Fizz little lamb\n" +
            "FizzBuzz fleece was Fizz as Buzz";

        Output output = FizzBuzzDetector.getOverlappings(input);

        Assert.Equal(expected, output.Result);
        Assert.Equal(9, output.Count);
    }

    [Fact]
    public void GetOverlappings_NullInput_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => FizzBuzzDetector.getOverlappings(null!));
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("123456")]
    public void GetOverlappings_InputTooShort_ThrowsArgumentException(
        string input)
    {
        Assert.Throws<ArgumentException>(
            () => FizzBuzzDetector.getOverlappings(input));
    }

    [Fact]
    public void GetOverlappings_InputTooLong_ThrowsArgumentException()
    {
        string input = new string('a', 101);

        Assert.Throws<ArgumentException>(
            () => FizzBuzzDetector.getOverlappings(input));
    }

    [Theory]
    [InlineData(7)]
    [InlineData(100)]
    public void GetOverlappings_ValidBoundaryLength_AcceptsInput(int length)
    {
        string input = new string('a', length);

        Output output = FizzBuzzDetector.getOverlappings(input);

        Assert.Equal(input, output.Result);
        Assert.Equal(0, output.Count);
    }
}