using Core.Generators;

namespace Tests.TestModules
{
    public class CityGenerator : IValueGenerator
    {
        public bool CanGenerate(Type type) => type == typeof(string);
        public object Generate(Type typeToGenerate, GeneratorContext context) => "Minsk";
    }

    public class Foo
    {
        public string City { get; set; }
    }

    public class Person
    {
        public string Name { get; }

        public Person(string name)
        {
            Name = name;
        }
    }
}