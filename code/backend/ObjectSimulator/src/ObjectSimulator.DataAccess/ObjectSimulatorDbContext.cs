using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess;

[ExcludeFromCodeCoverage]
public sealed class ObjectSimulatorDbContext : DbContext
{
    public DbSet<Class> Classes { get; set; }
    public DbSet<Method> Methods { get; set; }
    public DbSet<SimulatedAttribute> SimulatedAttributes { get; set; }
    public DbSet<SimulatedType> SimulatedTypes { get; set; }
    public DbSet<Access> Accesses { get; set; }
    public DbSet<Parameter> Parameters { get; set; }
    public DbSet<LocalVariable> LocalVariables { get; set; }
    public DbSet<CompositeMethod> CompositeMethods { get; set; }

    public ObjectSimulatorDbContext(DbContextOptions<ObjectSimulatorDbContext> options)
        : base(options)
    {
        Database.Migrate();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        TableConfigs(modelBuilder);
        PrimaryKeyConfigs(modelBuilder);
        NavigationConfigs(modelBuilder);
    }

    private static void TableConfigs(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Class>().ToTable("Classes");
        modelBuilder.Entity<Method>().ToTable("Methods");
        modelBuilder.Entity<SimulatedAttribute>().ToTable("SimulatedAttributes");
        modelBuilder.Entity<SimulatedType>().ToTable("SimulatedTypes");
        modelBuilder.Entity<Access>().ToTable("Accesses");
        modelBuilder.Entity<Parameter>().ToTable("Parameters");
        modelBuilder.Entity<LocalVariable>().ToTable("LocalVariables");
        modelBuilder.Entity<CompositeMethod>().ToTable("CompositeMethods");
    }

    private static void PrimaryKeyConfigs(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Method>().HasKey(m => m.Id);
        modelBuilder.Entity<SimulatedAttribute>().HasKey(a => a.Id);
        modelBuilder.Entity<SimulatedType>().HasKey(t => t.Id);
        modelBuilder.Entity<Access>().HasKey(a => a.Id);
        modelBuilder.Entity<Parameter>().HasKey(p => p.Id);
        modelBuilder.Entity<LocalVariable>().HasKey(lv => lv.Id);
    }

    private static void NavigationConfigs(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SimulatedType>()
            .HasMany(st => st.Methods)
            .WithOne();

        modelBuilder.Entity<Class>()
            .HasOne<Class>(c => c.BaseClass);

        modelBuilder.Entity<Class>()
            .HasMany(c => c.Attributes)
            .WithOne();

        modelBuilder.Entity<Method>()
            .HasMany(m => m.Parameters)
            .WithOne();

        modelBuilder.Entity<Method>()
            .HasMany(m => m.LocalVariables)
            .WithOne();

        modelBuilder.Entity<Method>()
            .HasOne<Access>(m => m.AccessType);

        modelBuilder.Entity<Method>()
            .HasOne<SimulatedType>(m => m.ReturnType);

        modelBuilder.Entity<Method>()
            .HasMany(m => m.InnerMethods);

        modelBuilder.Entity<SimulatedAttribute>()
            .HasOne<SimulatedType>(st => st.SimulatedType);

        modelBuilder.Entity<SimulatedAttribute>()
            .HasOne<Access>(st => st.AccessType);

        modelBuilder.Entity<Parameter>()
            .HasOne<SimulatedType>(p => p.SimulatedType);

        modelBuilder.Entity<LocalVariable>()
            .HasOne<SimulatedType>(lv => lv.SimulatedType);
    }
}
