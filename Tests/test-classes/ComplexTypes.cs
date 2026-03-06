using System;

namespace Faker.Tests.TestModels
{
    public class User
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }

    public class PrivateConstructorClass
    {
        public string Token { get; set; }

        private PrivateConstructorClass(string token)
        {
            Token = token;
        }
    }

    public class ExceptionConstructorClass
    {
        public int Number { get; set; }
        public string Text { get; set; }

        public ExceptionConstructorClass(int number, string text)
        {
            throw new Exception("The constructor is broken!");
        }

        public ExceptionConstructorClass(int number)
        {
            Number = number;
        }
    }

    public struct UserStruct
    {
        public double Score;
    }
}