namespace Playwright_Nunit.Nunit
{
    internal class NunitTask
    {
        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            Console.WriteLine("1");
        }
        [SetUp]
        public void Init()
        {
            Console.WriteLine("2");
        }

        [NonParallelizable]
        [Test]
        public void Test1()
        {
            Console.WriteLine("Null");
            Assert.Pass();
        }

        [Parallelizable]
        [Test, Order(100)]
        public void Test2()
        {
            Console.WriteLine("100");
            Assert.Pass();
        }

        [Test(Description ="fdsfsd"), Order(1)]
        [Parallelizable]
        public void Test3()
        {
            Console.WriteLine("1");

            Assert.Multiple(() =>
            {
                Assert.That(false, "Test Failed1");
                Assert.That(true, "Test Paseed");
                Assert.That(false, "Test False3");
                Assert.That(false, "Test False4");

            });

            Assert.Pass();
        }

        [TearDown]
        public void TearDown()
        {
            Console.WriteLine("3");
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            Console.WriteLine("4");
        }
    }
}
