using System.Diagnostics.CodeAnalysis;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Interfaces;

namespace ObjectSimulator.BusinessLogic;

[ExcludeFromCodeCoverage]
public class BaseService<Dto, E> : IBaseService<Dto> where E : class, IIdentifiable
{
    protected IGenericRepository<E> _repositorio;
    protected Func<E?, Dto?> _mapDomainToDto;
    protected Func<Dto, E> _mapDtoToDomain;

    public BaseService(IGenericRepository<E> repositorio, Func<E, Dto?> mapDomainToDto, Func<Dto, E?> mapDtoToDomain)
    {
        _repositorio = repositorio;
        _mapDomainToDto = mapDomainToDto;
        _mapDtoToDomain = mapDtoToDomain;
    }

    public virtual Dto? Create(Dto dto)
    {
        return _mapDomainToDto(_repositorio.Insert(_mapDtoToDomain(dto)));
    }

    public virtual bool Delete(long id)
    {
        _repositorio.Delete(id);
        return true;
    }

    public virtual bool Delete(Dto viewModel)
    {
        _repositorio.Delete(_mapDtoToDomain(viewModel));
        return true;
    }

    public virtual List<Dto?> GetAll()
    {
        return _repositorio.GetAll().ConvertAll(x => _mapDomainToDto(x));
    }

    public virtual Dto? GetById(long id)
    {
        E? domObj = _repositorio.GetById(id);
        return _mapDomainToDto(domObj);
    }

    public virtual Dto? Update(Dto viewModel)
    {
        return _mapDomainToDto(_repositorio.Update(_mapDtoToDomain(viewModel)));
    }
}
