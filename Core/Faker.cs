using Core.Generators;

namespace Core
{
    public class Faker : IFaker
    {
        private readonly Dictionary<Type, IValueGenerator> _primitiveGenerators;
        
        private readonly ComplexObjectGenerator _complexObjectGenerator;

        public Faker()
        {
            _complexObjectGenerator = new ComplexObjectGenerator();

            _primitiveGenerators = new Dictionary<Type, IValueGenerator>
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

        public T Create<T>() => (T)Create(typeof(T));

        public object Create(Type t)
        {
            var context = new GeneratorContext(this);

            if (_primitiveGenerators.TryGetValue(t, out var generator))
            {
                return generator.Generate(t, context);
            }

            return _complexObjectGenerator.Generate(t, context);
        }
    }
}