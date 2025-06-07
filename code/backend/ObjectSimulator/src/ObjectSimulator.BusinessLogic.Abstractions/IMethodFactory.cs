using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface IMethodFactory
{
    public Method CreateMethod(Class declaringClass, AddMethodArgs args);
}
