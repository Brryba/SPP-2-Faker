using NUnit.Framework;
using Core;
using Faker.Tests.TestModels;

namespace Faker.Tests
{
    [TestFixture]
    public class ComplexTypesTests
    {
        private IFaker _faker;

        [SetUp]
        public void Setup()
        {
            _faker = new Core.Faker();
        }

        [Test]
        public void Create_SimpleClass_PropertiesAreFilled()
        {
            var user = _faker.Create<User>();

            Assert.That(user, Is.Not.Null);
            Assert.That(string.IsNullOrEmpty(user.Name), Is.False);
            Assert.That(user.Age, Is.Not.EqualTo(0));
        }

        [Test]
        public void Create_PrivateConstructor_ObjectCreatedAndFilled()
        {
            var obj = _faker.Create<PrivateConstructorClass>();

            Assert.That(obj, Is.Not.Null);
            Assert.That(string.IsNullOrEmpty(obj.Token), Is.False);
        }

        [Test]
        public void Create_FaultyConstructor_FallsBackToNextConstructorAndFillsRest()
        {
            var obj = _faker.Create<ExceptionConstructorClass>();

            Assert.That(obj, Is.Not.Null);
            Assert.That(obj.Number, Is.Not.EqualTo(0)); 
            Assert.That(string.IsNullOrEmpty(obj.Text), Is.False); 
        }

        [Test]
        public void Create_Struct_FieldsAreFilled()
        {
            var str = _faker.Create<UserStruct>();

            Assert.That(str.Score, Is.Not.EqualTo(0.0));
        }
    }
}