using Allure.Net.Commons;
using Allure.NUnit;
using Allure.NUnit.Attributes;

namespace Playwright_Nunit
{

    public class Calculator
    {
        public double Add(double a, double b) => a + b;
        public double Subtract(double a, double b) => a - b;
        public double Multiply(double a, double b) => a * b;

        public double Divide(double a, double b)
        {
            if (b == 0)
                throw new DivideByZeroException("Деление на ноль ЗАПРЕЩЕНО.");
            return a / b;
        }
    }

    [TestFixture]
    [AllureNUnit]
    [AllureSuite("Тестирование калькулятора")]
    public class CalculatorTestsNew
    {
        private Calculator _calculator;

        [SetUp]
        public void Setup()
        {
            AllureApi.Step("", () =>
            {
                _calculator = new Calculator();
            });
        }

        [Test]
        [AllureTag("Smoke", "Math")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureDescription("Правильно ли складываются числа?")]
        public void Add_TwoPositiveNumbers_ReturnsCorrectSum()
        {
            double a = 15;
            double b = 25;
            double result = 0;

            AllureApi.Step($"", () =>
            {
                result = _calculator.Add(a, b);
            });

            AllureApi.Step("Сумма равна 40?", () =>
            {
                Assert.That(result, Is.EqualTo(40));
            });
        }

        [Test]
        [AllureTag("Failed")]
        [AllureSeverity(SeverityLevel.normal)]
        [AllureDescription("Провален тест из-за неверного ожидания")]
        public void Subtract_Numbers_FailsAssertion()
        {
            double result = 0;

            AllureApi.Step("", () =>
            {
                result = _calculator.Subtract(10, 3);
            });

            AllureApi.Step("ожидаем 8 вместо 7", () =>
            {
                Assert.That(result, Is.EqualTo(8));
            });
        }

        [Test]
        [AllureTag("Broken")]
        [AllureSeverity(SeverityLevel.blocker)]
        [AllureDescription("Статус при необработанном исключении DivideByZeroException")]
        public void Divide_ByZero_ThrowsUnhandledException()
        {
            AllureApi.Step("Делим на 0", () =>
            {
                // DivideByZeroException
                _calculator.Divide(10, 0);
            });
        }

        [Test]
        [AllureTag("Skiped", "Ignored")]
        [Ignore("В разработке (Серый статус)")]
        [AllureDescription("Можно писать что угодно, всё равно не отобразится...")]
        public void SquareRoot_NotImplementedYet()
        {
            AllureApi.Step("Пустотаааааа", () => { });
        }
    }
}
