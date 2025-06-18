using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface IInterfaceService
{
    public int AddInterface(AddInterfaceArgs args);
    public void RemoveInterface(int interfaceId);
    public List<AddInterfaceArgs> GetAllInterfaces();
}
