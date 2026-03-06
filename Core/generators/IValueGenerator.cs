namespace Core.Generators
{
    public class GeneratorContext
    {
        public IFaker Faker { get; }
        public FakerConfig Config { get; }

        public GeneratorContext(IFaker faker, FakerConfig config)
        {
            Faker = faker;
            Config = config;
        }
    }

    public interface IValueGenerator
    {
        object Generate(Type typeToGenerate, GeneratorContext context);
        bool CanGenerate(Type type);
    }
}