using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.WebApi.Test.TestData;
public static class AttributeTestData
{
    public static AddAttributeArgs GetClassAttributeDto()
    {
        return new("TestAttribute1", false, "int", "int", 1, 1);
    }
}
