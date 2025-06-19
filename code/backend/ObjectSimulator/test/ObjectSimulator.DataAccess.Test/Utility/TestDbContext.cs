using Microsoft.EntityFrameworkCore;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Test.Utility;

internal sealed class TestDbContext(DbContextOptions options)
    : DbContext(options)
{
    public DbSet<Method> Methods { get; set; }
    public DbSet<SimulatedAttribute> SimulatedAttributes { get; set; }
    public DbSet<SimulatedType> SimulatedTypes { get; set; }
    public DbSet<Access> Accesses { get; set; }
    public DbSet<Parameter> Parameters { get; set; }
    public DbSet<LocalVariable> LocalVariables { get; set; }
    public DbSet<CompositeMethod> CompositeMethods { get; set; }
    public DbSet<InnerMethodLink> InnerMethodLink { get; set; }
    public DbSet<Namespace> Namespaces { get; set; }
    public DbSet<ParameterInstance> ParameterInstances { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        PrimaryKeyConfigs(modelBuilder);
        NavigationConfigs(modelBuilder);
    }

    private static void PrimaryKeyConfigs(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Method>().HasKey(m => m.Id);
        modelBuilder.Entity<SimulatedAttribute>().HasKey(a => a.Id);
        modelBuilder.Entity<SimulatedType>().HasKey(t => t.Id);
        modelBuilder.Entity<Access>().HasKey(a => a.Id);
        modelBuilder.Entity<Parameter>().HasKey(p => p.Id);
        modelBuilder.Entity<LocalVariable>().HasKey(lv => lv.Id);
        modelBuilder.Entity<InnerMethodLink>().HasKey(im => im.Id);
        modelBuilder.Entity<Namespace>().HasKey(n => n.Id);
        modelBuilder.Entity<ParameterInstance>().HasKey(pi => pi.Id);
    }

    private static void NavigationConfigs(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<InnerMethodLink>()
            .HasMany(iml => iml.ParameterInstances)
            .WithOne();

        modelBuilder.Entity<ParameterInstance>()
            .HasOne(pi => pi.InstanceType)
            .WithMany()
            .HasForeignKey(pi => pi.InstanceTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Method>()
            .HasMany(m => m.InnerMethods)
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<InnerMethodLink>()
            .HasOne(im => im.InnerMethod)
            .WithMany()
            .HasForeignKey(im => im.InnerMethodId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SimulatedType>()
            .HasMany(st => st.Methods)
            .WithOne(m => m.DeclaringType)
            .HasForeignKey(m => m.DeclaringTypeId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SimulatedType>()
            .HasOne(st => st.Namespace)
            .WithMany(n => n.SimulatedTypes)
            .HasForeignKey(st => st.NamespaceId)
            .OnDelete(DeleteBehavior.Restrict);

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
            .HasOne(m => m.AccessType)
            .WithMany()
            .HasForeignKey(m => m.AccessTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Method>()
            .HasOne<SimulatedType>(m => m.ReturnType)
            .WithMany()
            .HasForeignKey(m => m.ReturnTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Method>()
            .HasMany(m => m.InnerMethods);

        modelBuilder.Entity<SimulatedAttribute>()
            .HasOne<SimulatedType>(st => st.ReferenceType)
            .WithMany()
            .HasForeignKey(st => st.ReferenceTypeId);

        modelBuilder.Entity<SimulatedAttribute>()
            .HasOne<SimulatedType>(st => st.InstanceType)
            .WithMany()
            .HasForeignKey(st => st.InstanceTypeId);

        modelBuilder.Entity<SimulatedAttribute>()
            .HasOne<Access>(st => st.AccessType)
            .WithMany()
            .HasForeignKey(st => st.AccessTypeId);

        modelBuilder.Entity<Parameter>()
            .HasOne<SimulatedType>(p => p.ReferenceType)
            .WithMany()
            .HasForeignKey(p => p.ReferenceTypeId);

        modelBuilder.Entity<LocalVariable>()
            .HasOne<SimulatedType>(lv => lv.ReferenceType)
            .WithMany()
            .HasForeignKey(lv => lv.ReferenceTypeId);

        modelBuilder.Entity<LocalVariable>()
            .HasOne<SimulatedType>(lv => lv.InstanceType)
            .WithMany()
            .HasForeignKey(lv => lv.InstanceTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Class>()
            .HasMany(c => c.Interfaces)
            .WithMany();

        modelBuilder.Entity<Namespace>()
            .HasOne<Namespace>(n => n.Parent)
            .WithMany();
    }
}
