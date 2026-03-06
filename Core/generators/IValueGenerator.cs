namespace Core.Generators
{
    public class GeneratorContext
    {
        public IFaker Faker { get; }
        public GeneratorContext(IFaker faker)
        {
            Faker = faker;
        }
    }

    public interface IValueGenerator
    {
        object Generate(Type typeToGenerate, GeneratorContext context);
        bool CanGenerate(Type type);
    }
}