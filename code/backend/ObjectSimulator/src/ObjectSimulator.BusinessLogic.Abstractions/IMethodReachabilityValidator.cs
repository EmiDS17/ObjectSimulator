using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface IMethodReachabilityValidator
{
    bool IsReachable(Class fromClass, Method fromMethod, Method targetMethod);
}
