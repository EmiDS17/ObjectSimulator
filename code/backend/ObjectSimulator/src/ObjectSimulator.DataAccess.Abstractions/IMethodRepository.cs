using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Abstractions;

public interface IMethodRepository
{

    public Method? GetById(int id);
    public void Update(Method method);
    public void Delete(Method method);
    public bool CheckIfIsUsed(int id);

}
