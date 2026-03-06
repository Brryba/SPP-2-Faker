using System.Collections;

namespace Core.Generators
{
    public class ListGenerator : IValueGenerator
    {
        public bool CanGenerate(Type type)
        {
            return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>);
        }

        public object Generate(Type typeToGenerate, GeneratorContext context)
        {
            Type itemType = typeToGenerate.GetGenericArguments()[0];

            var list = (IList)Activator.CreateInstance(typeToGenerate)!;

            int count = RandomProvider.Rnd.Next(2, 6);
            
            for (int i = 0; i < count; i++)
            {
                var item = context.Faker.Create(itemType);
                list.Add(item);
            }

            return list;
        }
    }
}