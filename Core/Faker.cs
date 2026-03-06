using Core.Generators;
using Faker.Core.Generators;

namespace Core
{
    public class Faker : IFaker
    {
        private readonly Dictionary<Type, IValueGenerator> _generators;

        public Faker()
        {
            _generators = new Dictionary<Type, IValueGenerator>
            {
                { typeof(int), new IntGenerator() },
                { typeof(string), new StringGenerator() }
            };
        }

        public T Create<T>()
        {
            return (T)Create(typeof(T));
        }

        public object Create(Type t)
        {
            if (_generators.TryGetValue(t, out var generator))
            {
                var context = new GeneratorContext(this);
                return generator.Generate(t, context);
            }

            return t.IsValueType ? Activator.CreateInstance(t) : null;
        }
    }
}