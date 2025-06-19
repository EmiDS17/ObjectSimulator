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
    public DbSet<ParameterInstance> ParameterInstances { get; set; }
    public DbSet<ApiKey> ApiKeys { get; set; }

    public ObjectSimulatorDbContext(DbContextOptions<ObjectSimulatorDbContext> options) : base(options)
    {
        if(Database.IsRelational())
        {
            Database.Migrate();
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        TableConfigs(modelBuilder);
        PrimaryKeyConfigs(modelBuilder);
        NavigationConfigs(modelBuilder);

        AccessSeedData(modelBuilder);
        NamespacesSeedData(modelBuilder);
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
        modelBuilder.Entity<ParameterInstance>().ToTable("ParameterInstances");
        modelBuilder.Entity<ApiKey>().ToTable("ApiKeys");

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
        modelBuilder.Entity<ParameterInstance>().HasKey(pi => pi.Id);
        modelBuilder.Entity<ApiKey>().HasKey(ak => ak.Id);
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
            .HasForeignKey(st => st.InstanceTypeId)
            .OnDelete(DeleteBehavior.Restrict);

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

    private static void AccessSeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Access>().HasData(
            new Access("public") { Id = 1 },
            new Access("private") { Id = 2 },
            new Access("protected") { Id = 3 }
        );
    }

    private static void NamespacesSeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Namespace>().HasData(
            new Namespace("System") { Id = 1 }
        );
    }

    private static void BaseTypesSeedData(ModelBuilder modelBuilder)
    {
        var integerType = new SimulatedType { Id = 1, Name = "int", NamespaceId = 1 };

        var stringType = new SimulatedType { Id = 2, Name = "string", NamespaceId = 1 };

        var booleanType = new SimulatedType { Id = 3, Name = "bool", NamespaceId = 1 };

        var voidType = new SimulatedType { Id = 5, Name = "void", NamespaceId = 1 };

        modelBuilder.Entity<SimulatedType>()
            .HasData(
                integerType,
                stringType,
                booleanType,
                voidType
            );
    }

    private static void ObjectClassSeedData(ModelBuilder modelBuilder)
    {
        var objectClass = new Class
        {
            Id = 4,
            Name = "Object",
            IsAbstract = false,
            IsSealed = false,
            BaseClass = null,
            NamespaceId = 1
        };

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
