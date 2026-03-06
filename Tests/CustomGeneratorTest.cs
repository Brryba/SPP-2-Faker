using NUnit.Framework;
using Core;
using Tests.TestModules;

namespace Tests
{
    [TestFixture]
    public class FakerConfigTests
    {
        [Test]
        public void Create_WithConfigForProperty_UsesCustomGenerator()
        {
            var config = new FakerConfig();
            config.Add<Foo, string>(foo => foo.City, new CityGenerator());
            var faker = new Core.Faker(config);

            var fooObj = faker.Create<Foo>();

            Assert.That(fooObj.City, Is.EqualTo("Minsk"));
        }

        [Test]
        public void Create_WithConfigForImmutableObject_UsesCustomGeneratorInConstructor()
        {
            var config = new FakerConfig();
            config.Add<Person, string>(p => p.Name, new CityGenerator());
            var faker = new Core.Faker(config);

            var person = faker.Create<Person>();

            Assert.That(person.Name, Is.EqualTo("Minsk")); 
        }
    }
}