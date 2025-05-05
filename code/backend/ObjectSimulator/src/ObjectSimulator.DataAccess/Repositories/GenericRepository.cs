using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Interfaces;

namespace ObjectSimulator.DataAccess.Repositories;

[ExcludeFromCodeCoverage]
public class GenericRepository<E>(DbContext context) : IGenericRepository<E> where E : class, IIdentifiable
{
    protected DbContext Context { get; set; } = context;

    public virtual List<E> GetAll() => [.. Context.Set<E>()];

    public virtual E? GetById(long id) => Context.Set<E>().Where(x => x.Id == id).FirstOrDefault();

    public virtual E? GetOneByExpression(Expression<Func<E, bool>> condition, List<string>? inclusiones = null)
        => GetDataSet(inclusiones).Where(condition).FirstOrDefault();

    public virtual List<E> Filter(Func<E, bool> predicado, List<string>? inclusiones = null)
        => [.. GetDataSet(inclusiones).Where(predicado)];

    public virtual E Insert(E entity)
    {
        Context.Set<E>().Add(entity);
        SaveChanges();
        return entity;
    }

    public E Update(E entity)
    {
        Context.Entry(entity).State = EntityState.Modified;
        SaveChanges();
        return entity;
    }

    public E UpSert(E entity)
    {
        Context.Entry(entity).State = entity.Id == 0 ? EntityState.Added : EntityState.Modified;
        SaveChanges();
        return entity;
    }

    public void Delete(E entity)
    {
        Context.Set<E>().Attach(entity);
        Context.Set<E>().Remove(entity);
        SaveChanges();
    }

    public void Delete(long key)
    {
        E? entity = Context.Set<E>().Where(x => x.Id == key).FirstOrDefault();
        if(entity != null)
        {
            Context.Set<E>().Remove(entity);
            SaveChanges();
        }
    }

    public bool CheckConnection()
    {
        return Context.Database.EnsureCreated();
    }

    public void SaveChanges()
    {
        Context.SaveChanges();
    }

    private IQueryable<E> GetDataSet(List<string>? inclusiones = null)
    {
        IQueryable<E> consulta = Context.Set<E>();
        if(inclusiones != null)
        {
            foreach(var include in inclusiones)
            {
                consulta = consulta.Include(include);
            }
        }
        return consulta;
    }
}
