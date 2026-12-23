using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YoutubeBlog.Entity.Entities;

namespace YoutubeBlog.Data.Mappings
{
    public class RoleMap : IEntityTypeConfiguration<AppRole>
    {
        public void Configure(EntityTypeBuilder<AppRole> builder)
        {
			// Primary key
			builder.HasKey(r => r.Id);

			// Index for "normalized" role name to allow efficient lookups
			builder.HasIndex(r => r.NormalizedName).HasName("RoleNameIndex").IsUnique();

			// Maps to the AspNetRoles table
			builder.ToTable("AspNetRoles");

			// A concurrency token for use with the optimistic concurrency checking
			builder.Property(r => r.ConcurrencyStamp).IsConcurrencyToken();

			// Limit the size of columns to use efficient database types
			builder.Property(u => u.Name).HasMaxLength(256);
			builder.Property(u => u.NormalizedName).HasMaxLength(256);

			// The relationships between Role and other entity types
			// Note that these relationships are configured with no navigation properties

			// Each Role can have many entries in the UserRole join table
			builder.HasMany<AppUserRole>().WithOne().HasForeignKey(ur => ur.RoleId).IsRequired();

			// Each Role can have many associated RoleClaims
			builder.HasMany<AppRoleClaim>().WithOne().HasForeignKey(rc => rc.RoleId).IsRequired();

			builder.HasData(
				new AppRole
				{
					Id = Guid.Parse("38AB9649-1EF0-41C6-A94D-3C3DCAA0DFEB"),
					Name = "Admin",
					NormalizedName = "ADMIN",
					ConcurrencyStamp = "D46700BC-DA25-4E80-AD70-3E9871EAEF04"
				},
				new AppRole
				{
					Id = Guid.Parse("A8155AF2-5444-4EA7-AE1D-EF1728CBE192"),
					Name = "User",
					NormalizedName = "USER",
					ConcurrencyStamp = "B5A3E152-3A06-4899-8E2A-58E638FDCA50"
				},
				new AppRole
				{
					Id = Guid.Parse("4EEA288E-B966-4F8E-A72A-DF04C9686312"),
					Name = "Moderator",
					NormalizedName = "MODERATOR",
					ConcurrencyStamp = "56052E30-EB37-4A85-9482-63F4649A63ED"
				}
			);
		}
    }
}
