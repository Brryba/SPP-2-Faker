using Core.Generators;

namespace Faker.Core.Generators
{
    public class IntGenerator : IValueGenerator
    {
        private readonly Random _random = new Random();

        public object Generate(Type typeToGenerate, GeneratorContext context)
        {
            return _random.Next();
        }
    }

    public class StringGenerator : IValueGenerator
    {
        public object Generate(Type typeToGenerate, GeneratorContext context)
        {
            return Guid.NewGuid().ToString(); 
        }
    }
}