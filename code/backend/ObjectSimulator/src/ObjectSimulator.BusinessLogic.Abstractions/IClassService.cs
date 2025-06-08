using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface IClassService
{
    public ClassDto CreateClass(ClassDto classDto);

    public Class CreateClass(
        AddClassInitialDataArgs addClassInitialData,
        List<AddAttributeArgs> attributes,
        List<AddMethodArgs> methods
    );

    public void DeleteClass(int id);

    public void ModifyClass(
        int id,
        AddClassInitialDataArgs newInitialData
    );

    public ClassListDto GetAllClasses();

    public ClassDto GetClass(int classId);

    public ExecutedMethodResultDto ExecuteMethod(int referenceId, ExecuteMethodDto args);

    public void ImplementInterface(int classId, ImplementInterfaceArgs args);
    public void RemoveInterfaceImplementation(int classId, int interfaceId);
}
