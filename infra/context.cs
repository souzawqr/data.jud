using System;
using Microsoft.EntityFrameworkCore;
using domain.entities;

public class context : DbContext
{
	public context(DbContextOptions<context> options) : base(options)
	{
		
	}
	public DbSet<User> Users { get; set; }


}
