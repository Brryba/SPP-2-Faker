using Core.Generators;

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
                { typeof(string), new StringGenerator() },
                { typeof(bool), new BoolGenerator() },
                { typeof(byte), new ByteGenerator() },
                { typeof(char), new CharGenerator() },
                { typeof(double), new DoubleGenerator() },
                { typeof(float), new FloatGenerator() },
                { typeof(long), new LongGenerator() },
                { typeof(short), new ShortGenerator() },
                { typeof(DateTime), new DateTimeGenerator() }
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