using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.Domain.Test;

[TestClass]
public class ClassTest
{
    private Class _class = null!;

    [TestInitialize]
    public void Setup()
    {
        var objectClass = new Class("Object", false, false, null);

        _class = new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: objectClass,
            attributes: null,
            methods: null
        );
    }
}
