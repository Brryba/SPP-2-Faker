using NUnit.Framework;
using Core;
using Faker.Tests.TestModels;

namespace Tests
{
    [TestFixture]
    public class ListTest
    {
        private IFaker _faker;

        [SetUp]
        public void Setup()
        {
            _faker = new Core.Faker();
        }

        [Test]
        public void Create_ListOfInts_ReturnsPopulatedList()
        {
            var ints = _faker.Create<List<int>>();

            Assert.That(ints, Is.Not.Null);
            Assert.That(ints.Count, Is.GreaterThan(0)); 
            Assert.That(ints[0], Is.TypeOf<int>());
            Assert.That(ints[1], Is.Not.EqualTo(0));
        }

        [Test]
        public void Create_ListOfComplexObjects_ReturnsPopulatedListWithUsers()
        {
            var users = _faker.Create<List<User>>();

            Assert.That(users, Is.Not.Null);
            Assert.That(users.Count, Is.GreaterThan(0));
            
            var firstUser = users[0];
            Assert.That(firstUser, Is.Not.Null);
            Assert.That(string.IsNullOrEmpty(firstUser.Name), Is.False);
            Assert.That(firstUser.Age, Is.Not.EqualTo(0));
        }

        [Test]
        public void Create_NestedList_ReturnsListOfLists()
        {
            var nestedList = _faker.Create<List<List<int>>>();

            Assert.That(nestedList, Is.Not.Null);
            Assert.That(nestedList.Count, Is.GreaterThan(0));

            var innerList = nestedList[0];
            Assert.That(innerList, Is.Not.Null);
            Assert.That(innerList, Is.TypeOf<List<int>>());
            Assert.That(innerList.Count, Is.GreaterThan(0));
        }
    }
}