using Core.Generators;

namespace Core
{
    public class Faker : IFaker
    {
        private readonly List<IValueGenerator> _generators;
        private readonly ComplexObjectGenerator _complexObjectGenerator;

        private readonly Stack<Type> _typeStack = new();

        public Faker()
        {
            _complexObjectGenerator = new ComplexObjectGenerator();
            _generators = new List<IValueGenerator>
            {
                new IntGenerator(),
                new StringGenerator(),
                new BoolGenerator(),
                new ByteGenerator(),
                new CharGenerator(),
                new DoubleGenerator(),
                new FloatGenerator(),
                new LongGenerator(),
                new ShortGenerator(),
                new DateTimeGenerator(),
                new ListGenerator()
            };
        }

        public T Create<T>() => (T)Create(typeof(T));

        public object Create(Type t)
        {
            if (_typeStack.Contains(t))
            {
                return t.IsValueType ? Activator.CreateInstance(t) : null;
            }

            _typeStack.Push(t);

            var context = new GeneratorContext(this);

            foreach (var generator in _generators)
            {
                if (generator.CanGenerate(t))
                {
                    return generator.Generate(t, context);
                }
            }

            return _complexObjectGenerator.Generate(t, context);
        }
    }
}