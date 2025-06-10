using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess;

[ExcludeFromCodeCoverage]
public sealed class ObjectSimulatorDbContext : DbContext
{
    public DbSet<Method> Methods { get; set; }
    public DbSet<SimulatedAttribute> SimulatedAttributes { get; set; }
    public DbSet<SimulatedType> SimulatedTypes { get; set; }
    public DbSet<Access> Accesses { get; set; }
    public DbSet<Parameter> Parameters { get; set; }
    public DbSet<LocalVariable> LocalVariables { get; set; }
    public DbSet<InnerMethodLink> InnerMethodLink { get; set; }
    public DbSet<CompositeMethod> CompositeMethods { get; set; }
    public DbSet<Namespace> Namespaces { get; set; }

    public ObjectSimulatorDbContext(DbContextOptions<ObjectSimulatorDbContext> options) : base(options)
    {
        Database.Migrate();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        TableConfigs(modelBuilder);
        PrimaryKeyConfigs(modelBuilder);
        NavigationConfigs(modelBuilder);

        AccessSeedData(modelBuilder);
        BaseTypesSeedData(modelBuilder);
        ObjectClassSeedData(modelBuilder);
    }

    private static void TableConfigs(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SimulatedAttribute>().ToTable("SimulatedAttributes");
        modelBuilder.Entity<Access>().ToTable("Accesses");
        modelBuilder.Entity<Parameter>().ToTable("Parameters");
        modelBuilder.Entity<LocalVariable>().ToTable("LocalVariables");
        modelBuilder.Entity<InnerMethodLink>().ToTable("InnerMethodLink");
        modelBuilder.Entity<Namespace>().ToTable("Namespaces");

        modelBuilder.Entity<SimulatedType>()
            .ToTable("SimulatedTypes")
            .HasDiscriminator<string>("Discriminator")
            .HasValue<SimulatedType>("SimulatedType")
            .HasValue<Class>("Class")
            .HasValue<Interface>("Interface");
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
    }

    private static void NavigationConfigs(ModelBuilder modelBuilder)
    {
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
            .WithMany()
            .HasForeignKey(st => st.NamespaceId);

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
            .HasForeignKey(st => st.InstanceTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SimulatedAttribute>()
            .HasOne<Access>(st => st.AccessType)
            .WithMany()
            .HasForeignKey(st => st.AccessTypeId);

        modelBuilder.Entity<Parameter>()
            .HasOne<SimulatedType>(p => p.SimulatedType)
            .WithMany()
            .HasForeignKey(p => p.SimulatedTypeId);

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

    private static void AccessSeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Access>().HasData(
            new Access("public") { Id = 1 },
            new Access("private") { Id = 2 },
            new Access("protected") { Id = 3 }
        );
    }

    private static void BaseTypesSeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SimulatedType>()
            .HasData(
                new SimulatedType("int") { Id = 1 },
                new SimulatedType("string") { Id = 2 },
                new SimulatedType("bool") { Id = 3 });
    }

    private static void ObjectClassSeedData(ModelBuilder modelBuilder)
    {
        var objectClass = new Class("Object", false, false, null) { Id = 4 };

        var toStringMethod = new CompositeMethod
        {
            Id = 1,
            Name = "ToString",
            ReturnTypeId = 2,
            AccessTypeId = 1,
            DeclaringTypeId = 4
        };

        var equalsMethod = new CompositeMethod
        {
            Id = 2,
            Name = "Equals",
            ReturnTypeId = 3,
            AccessTypeId = 1,
            DeclaringTypeId = 4
        };

        modelBuilder.Entity<Class>().HasData(
            objectClass
        );

        modelBuilder.Entity<CompositeMethod>().HasData(
            toStringMethod,
            equalsMethod
        );
    }
}
