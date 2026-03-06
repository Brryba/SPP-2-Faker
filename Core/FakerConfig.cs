using System.Linq.Expressions;
using Core.Generators;

namespace Core
{
    public class FakerConfig
    {
        private readonly Dictionary<Type, 
            Dictionary<string, IValueGenerator>> _generators = new();

        public void Add<TClass, TProp>(Expression<Func<TClass, TProp>> expression, IValueGenerator generator)
        {
            if (expression.Body is MemberExpression member)
            {
                Type type = typeof(TClass);
                if (!_generators.TryGetValue(type, out var typeGenerators))
                {
                    typeGenerators = new Dictionary<string, IValueGenerator>(StringComparer.OrdinalIgnoreCase);
                    _generators[type] = typeGenerators;
                }

                typeGenerators[member.Member.Name] = generator;
            }
        }

        public IValueGenerator GetGenerator(Type targetType, string memberName)
        {
            if (_generators.TryGetValue(targetType, out var typeConfigs) &&
                typeConfigs.TryGetValue(memberName, out var generator))
            {
                return generator;
            }
            return null;
        }
    }
}