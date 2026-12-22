using Allure.NUnit;
using CalculatorApp;
using NUnit.Framework;

namespace CalculatorApp.Tests;

[TestFixture]
[AllureNUnit]
public class CalculatorTests
{
    private Calculator _calculator;

    [SetUp]
    [Author("ME", "email")]
    public void Setup()
    {
        _calculator = new Calculator();
        TestContext.Out.WriteLine(">>> SetUp: New object Calculator is created. <<<");
    }

    [TearDown]
    public void Teardown()
    {
        _calculator = null!;
        TestContext.Out.WriteLine(">>> TearDown: Insert is Null now. <<<");
    }

    //For OneTime Only once in the beginning and at the end of the full tests)
    //TestContext.Progress.WriteLine(">>> [OneTimeSetUp] <<<");
    //TestContext.Progress.WriteLine(">>> [TEAR DOWN ONE] <<<");

    [Test]
    public void Add_TwoNumbers_ReturnsSum()
    {
        int result = _calculator.Add(3, 5);
        Assert.That(result, Is.EqualTo(8));
        Assert.AreEqual(3, result);
        Assert.AreNotSame(3, result);
    }

    [TestCase(10, 4, 6)]
    [TestCase(5, 10, -5)]
    [TestCase(0, 0, 0)]
    public void Subtract_ValidInputs_ReturnsDifference(int a, int b, int expected)
    {
        int result = _calculator.Subtract(a, b);
        Assert.That(result, Is.EqualTo(expected));
    }

    [TestCase(3, 4, 12)]
    [TestCase(-2, 5, -10)]
    [TestCase(0, 100, 0)]
    public void Multiply_ValidInputs_ReturnsProduct(int a, int b, int expected)
    {
        int result = _calculator.Multiply(a, b);
        Assert.That(result, Is.EqualTo(expected));
    }

    [TestCase(10, 2, 5)]
    [TestCase(-6, 2, -3)]
    public void Divide_ValidInputs_ReturnsQuotient(int a, int b, double expected)
    {
        double result = _calculator.Divide(a, b);
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void Divide_ByZero_ThrowsDivideByZeroException()
    {
        Assert.Throws<DivideByZeroException>(() => _calculator.Divide(10, 0));
    }
}