using System.Linq.Expressions;
using ObjectSimulator.Domain.Interfaces;

namespace ObjectSimulator.DataAccess.Abstractions;

public interface IGenericRepository<E> where E : class, IIdentifiable
{
    List<E> GetAll();

    E? GetById(long id);

    List<E> Filter(Func<E, bool> predicado, List<string>? inclusiones = null);

    E Insert(E entity);

    E Update(E entity);

    E UpSert(E entity);

    E? GetOneByExpression(Expression<Func<E, bool>> condicion, List<string>? inclusiones = null);

    void SaveChanges();

    void Delete(E entity);

    void Delete(long key);

    bool CheckConnection();
}
