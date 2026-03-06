using Core;
using NUnit.Framework;
using Faker.Tests.TestModels;

namespace Tests
{
    [TestFixture]
    public class CyclicTest
    {
        private IFaker _faker;

        [SetUp]
        public void Setup()
        {
            _faker = new Core.Faker();
        }

        [Test]
        public void Create_CyclicDependency_DoesNotThrowStackOverflow()
        {
            var a = _faker.Create<A>();

            Assert.That(a, Is.Not.Null);
            Assert.That(a.BProp, Is.Not.Null);
            Assert.That(a.BProp.CProp, Is.Not.Null);

            Assert.That(a.BProp.CProp.AProp, Is.Null);
        }
    }
}