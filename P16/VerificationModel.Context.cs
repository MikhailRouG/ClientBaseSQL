namespace P16
{

using System;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;


public partial class DataBaseEntities : DbContext
{
    public DataBaseEntities()
        : base("name=DataBaseEntities")
    {

    }

    protected override void OnModelCreating(DbModelBuilder modelBuilder)
    {
        throw new UnintentionalCodeFirstException();
    }


    public virtual DbSet<Verification> Verification { get; set; }

}

}

