using System.Collections;

namespace Playwright_Nunit.Nunit
{
    internal class NunitPreparation
    {
        public static IEnumerable TestsData
        {
            get
            {
                yield return new TestCaseData(12, 3).Returns(4);
                yield return new TestCaseData(15, 5).Returns(3);
            }
        }
        private bool isStarted;

        [SetUp]
        public void Init()
        {
            isStarted = true;
        }

        [TearDown]
        public void TearDown()
        {
            isStarted = false;
        }

        [Test]
        [TestCase("Alosha", "not", "Tadam")]
        public void test0(string a, string b, string c)
        {
            Assert.That(a + b, Is.Not.EqualTo(c));
        }
        //[TestCase(5, 2, 10)]
        //private static IEnumerable<string> test2() {
        //    string a = "fdgdf";
        //    yield return a;
        //}
        [TestCaseSource(nameof(TestsData))]
        public int test1(int a, int b)
        {
            return a / b;
        }

        [Test(Description = "TestDescription"), Combinatorial, Order(0)]
        [DefaultFloatingPointTolerance(0.1)]
        //[Ignore("Potomy chto")]
        //[DependsOnTest(nameof(test1))]
        //[MaxTime(100, WarningTime = 9)]
        public void test2([Values(1, 2, 3)] int x, [Values("A", "B")] string s) //same with Pairwase
        {
            Assert.That(x, Is.GreaterThan(0));
            Assert.That(s, Is.Not.Null);
        }

        [Test]
        public void test3()
        {
            Assert.Pass("Message");
        }

        //[Sequential] параметры будут сравниваться параллельно, а не на всем наборе данных
        [Test, Repeat(4)]
        public void test4([Values(1, 2, 3)] int x, [Random(10, 20, 2)] int s)
        {
            Assert.That(x, Is.GreaterThan(0));
            //Assert.That(s, Is.InRange(10, 12));
        }

        private static string[] b = ["aregd"];
        [Test]
        [TestCaseSource(nameof(b))]
        public void test5(string a)
        {
            a = "aregd";

            //using (Assert.EnterMultipleScope()) {
            //    Assert.That(b[0].Equals(a));
            //}

            Assert.Multiple(() =>
            {
                Assert.That(b[0].Equals(a));
            });
        }
    }
}