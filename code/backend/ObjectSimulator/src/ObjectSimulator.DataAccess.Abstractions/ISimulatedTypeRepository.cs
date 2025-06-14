using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Abstractions;

public interface ISimulatedTypeRepository
{
    public void Add(SimulatedType simulatedType);
    public SimulatedType? GetByName(string name);
    public SimulatedType? GetById(int id);
}
