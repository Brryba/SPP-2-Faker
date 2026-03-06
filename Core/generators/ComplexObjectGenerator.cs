using System.Reflection;

namespace Core.Generators
{
    public class ComplexObjectGenerator : IValueGenerator
    {
        public object Generate(Type typeToGenerate, GeneratorContext context)
        {
            var constructors = typeToGenerate
                .GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .OrderByDescending(c => c.GetParameters().Length);

            object createdObject = null;
            var usedParameterNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var constructor in constructors)
            {
                try
                {
                    var parameters = constructor.GetParameters();
                    var parameterValues = new object[parameters.Length];
                    usedParameterNames.Clear();

                    for (int i = 0; i < parameters.Length; i++)
                    {
                        var param = parameters[i];
                        var customGenerator = context.Config?.GetGenerator(typeToGenerate, param.Name);

                        if (customGenerator != null)
                        {
                            parameterValues[i] = customGenerator.Generate(param.ParameterType, context);
                        }
                        else
                        {
                            parameterValues[i] = context.Faker.Create(param.ParameterType);
                        }

                        usedParameterNames.Add(param.Name);
                    }

                    createdObject = constructor.Invoke(parameterValues);
                    break;
                }
                catch
                {
                    // ignored, move to next iteration
                }
            }

            if (createdObject == null && typeToGenerate.IsValueType)
            {
                createdObject = Activator.CreateInstance(typeToGenerate);
                usedParameterNames.Clear();
            }

            if (createdObject == null) return null;

            PopulateFieldsAndProperties(createdObject, typeToGenerate, usedParameterNames, context);

            return createdObject;
        }

        private void PopulateFieldsAndProperties(object obj, Type type, HashSet<string> usedParameterNames, GeneratorContext context)
        {
            var properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(p => p.CanWrite && p.SetMethod != null && p.SetMethod.IsPublic)
                .Where(p => p.GetIndexParameters().Length == 0);

            foreach (var prop in properties)
            {
                if (!usedParameterNames.Contains(prop.Name))
                {
                    var customGenerator = context.Config?.GetGenerator(type, prop.Name);
            
                    var value = customGenerator != null 
                        ? customGenerator.Generate(prop.PropertyType, context) 
                        : context.Faker.Create(prop.PropertyType);
                
                    prop.SetValue(obj, value);
                }
            }

            var fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public);

            foreach (var field in fields)
            {
                if (!usedParameterNames.Contains(field.Name))
                {
                    var customGenerator = context.Config?.GetGenerator(type, field.Name);
            
                    var value = customGenerator != null 
                        ? customGenerator.Generate(field.FieldType, context) 
                        : context.Faker.Create(field.FieldType);
                
                    field.SetValue(obj, value);
                }
            }
        }

        public bool CanGenerate(Type type) => !type.IsAbstract && !type.IsInterface;
    }
}