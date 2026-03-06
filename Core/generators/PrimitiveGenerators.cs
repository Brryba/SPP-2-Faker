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
        public bool CanGenerate(Type type) => type == typeof(int);
    }

    public class StringGenerator : IValueGenerator
    {
        public object Generate(Type typeToGenerate, GeneratorContext context)
        {
            return Guid.NewGuid().ToString(); 
        }
        public bool CanGenerate(Type type) => type == typeof(string);
    }

    public class BoolGenerator : IValueGenerator
    {
        public object Generate(Type typeToGenerate, GeneratorContext context) => 
            RandomProvider.Rnd.Next(2) == 0;
        
        public bool CanGenerate(Type type) => type == typeof(bool);
    }

    public class ByteGenerator : IValueGenerator
    {
        public object Generate(Type typeToGenerate, GeneratorContext context) => 
            (byte)RandomProvider.Rnd.Next(256);
        public bool CanGenerate(Type type) => type == typeof(byte);
    }

    public class CharGenerator : IValueGenerator
    {
        public object Generate(Type typeToGenerate, GeneratorContext context) => 
            (char)RandomProvider.Rnd.Next('a', 'z' + 1);
        public bool CanGenerate(Type type) => type == typeof(char);
    }

    public class DoubleGenerator : IValueGenerator
    {
        public object Generate(Type typeToGenerate, GeneratorContext context) => 
            RandomProvider.Rnd.NextDouble() * 1000.0;
        public bool CanGenerate(Type type) => type == typeof(double);
    }

    public class FloatGenerator : IValueGenerator
    {
        public object Generate(Type typeToGenerate, GeneratorContext context) => 
            (float)(RandomProvider.Rnd.NextDouble() * 1000.0);
        public bool CanGenerate(Type type) => type == typeof(float);
    }

    public class LongGenerator : IValueGenerator
    {
        public object Generate(Type typeToGenerate, GeneratorContext context) => 
            RandomProvider.Rnd.NextInt64();
        public bool CanGenerate(Type type) => type == typeof(long);
    }

    public class ShortGenerator : IValueGenerator
    {
        public object Generate(Type typeToGenerate, GeneratorContext context) => 
            (short)RandomProvider.Rnd.Next(short.MinValue, short.MaxValue);
        
        public bool CanGenerate(Type type) => type == typeof(short);
    }
}