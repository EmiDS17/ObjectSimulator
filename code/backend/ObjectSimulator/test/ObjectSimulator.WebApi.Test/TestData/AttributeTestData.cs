using ObjectSimulator.Domain.Dtos.ClassServiceDTOs;

namespace ObjectSimulator.WebApi.Test.TestData;
public static class AttributeTestData
{
    public static AddAttributeArgs GetClassAttributeDto()
    {
        return new("TestAttribute1", "int", "int", 1, 1);
    }
}
