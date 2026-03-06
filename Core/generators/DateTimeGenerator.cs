namespace Core.Generators
{
    public class DateTimeGenerator : IValueGenerator
    {
        public object Generate(Type typeToGenerate, GeneratorContext context)
        {
            int range = (DateTime.Today - DateTime.Today.AddYears(-100)).Days;
            return DateTime.Today.AddDays(-RandomProvider.Rnd.Next(range))
                .AddSeconds(RandomProvider.Rnd.Next(86400));
        }
        public bool CanGenerate(Type type) => type == typeof(DateTime);
    }
}