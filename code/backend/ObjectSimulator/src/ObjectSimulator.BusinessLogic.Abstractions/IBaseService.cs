namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface IBaseService<Dto>
{
    IList<Dto> GetAll();
    Dto GetById(long id);
    Dto? Create(Dto viewModel);
    Dto Update(Dto viewModel);
    bool Delete(long id);
    bool Delete(Dto viewModel);
}
