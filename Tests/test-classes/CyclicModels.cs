namespace Faker.Tests.TestModels
{
    public class A
    {
        public B BProp { get; set; }
    }

    public class B
    {
        public C CProp { get; set; }
    }

    public class C
    {
        public A AProp { get; set; }
    }
}