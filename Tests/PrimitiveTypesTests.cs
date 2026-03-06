using NUnit.Framework;
using Core;

namespace Tests
{
    [TestFixture]
    public class PrimitiveTypesTests
    {
        private IFaker _faker;

        [SetUp]
        public void Setup()
        {
            _faker = new Core.Faker();
        }

        [Test]
        public void Create_Int_ReturnsDifferentRandomValues()
        {
            var value1 = _faker.Create<int>();
            var value2 = _faker.Create<int>();

            Assert.That(value1, Is.TypeOf<int>());
            Assert.That(value2, Is.TypeOf<int>());
            Assert.That(value1, Is.Not.EqualTo(value2)); 
        }

        [Test]
        public void Create_String_ReturnsRandomString()
        {
            var str = _faker.Create<string>();

            Assert.That(string.IsNullOrEmpty(str), Is.False);
            Assert.That(str, Is.TypeOf<string>());
        }

        [Test]
        public void Create_Double_ReturnsDifferentRandomValues()
        {
            var value1 = _faker.Create<double>();
            var value2 = _faker.Create<double>();

            Assert.That(value1, Is.TypeOf<double>());
            Assert.That(value2, Is.TypeOf<double>());
            Assert.That(value1, Is.Not.EqualTo(value2)); 
        }
        
        [Test]
        public void Create_DateTime_ReturnsValidDate()
        {
            var date = _faker.Create<DateTime>();
            
            Assert.That(date, Is.TypeOf<DateTime>());
            Assert.That(date, Is.Not.EqualTo(default(DateTime)));
            Assert.That(date, Is.LessThanOrEqualTo(DateTime.Now));
        }
    }
}