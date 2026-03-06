namespace Core.Generators
{
    internal static class RandomProvider
    {
        public static readonly Random Rnd = new();
    }
    
    public class IntGenerator : IValueGenerator
    {
        public object Generate(Type typeToGenerate, GeneratorContext context) => 
            RandomProvider.Rnd.Next();
    }

    public class StringGenerator : IValueGenerator
    {
        public object Generate(Type typeToGenerate, GeneratorContext context)
        {
            return Guid.NewGuid().ToString(); 
        }
    }

    public class BoolGenerator : IValueGenerator
    {
        public object Generate(Type typeToGenerate, GeneratorContext context) => 
            RandomProvider.Rnd.Next(2) == 0;
    }

    public class ByteGenerator : IValueGenerator
    {
        public object Generate(Type typeToGenerate, GeneratorContext context) => 
            (byte)RandomProvider.Rnd.Next(256);
    }

    public class CharGenerator : IValueGenerator
    {
        public object Generate(Type typeToGenerate, GeneratorContext context) => 
            (char)RandomProvider.Rnd.Next('a', 'z' + 1);
    }

    public class DoubleGenerator : IValueGenerator
    {
        public object Generate(Type typeToGenerate, GeneratorContext context) => 
            RandomProvider.Rnd.NextDouble() * 1000.0;
    }

    public class FloatGenerator : IValueGenerator
    {
        public object Generate(Type typeToGenerate, GeneratorContext context) => 
            (float)(RandomProvider.Rnd.NextDouble() * 1000.0);
    }

    public class LongGenerator : IValueGenerator
    {
        public object Generate(Type typeToGenerate, GeneratorContext context) => 
            RandomProvider.Rnd.NextInt64();
    }

    public class ShortGenerator : IValueGenerator
    {
        public object Generate(Type typeToGenerate, GeneratorContext context) => 
            (short)RandomProvider.Rnd.Next(short.MinValue, short.MaxValue);
    }
}