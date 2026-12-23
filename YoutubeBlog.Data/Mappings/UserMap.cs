using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.IdentityModel.Tokens;
using YoutubeBlog.Entity.Entities;

namespace YoutubeBlog.Data.Mappings
{
    public class UserMap : IEntityTypeConfiguration<AppUser>
    {
		public void Configure(EntityTypeBuilder<AppUser> builder)
		{
			builder.HasKey(u => u.Id);

			// Indexes for "normalized" username and email, to allow efficient lookups
			builder.HasIndex(u => u.NormalizedUserName).HasName("UserNameIndex").IsUnique();
			builder.HasIndex(u => u.NormalizedEmail).HasName("EmailIndex");

			// Maps to the AspNetUsers tabuilderle
			builder.ToTable("AspNetUsers");

			// A concurrency token for use with the optimistic concurrency checking
			builder.Property(u => u.ConcurrencyStamp).IsConcurrencyToken();

			// Limit the size of columns to use efficient databuilderase types
			builder.Property(u => u.UserName).HasMaxLength(256);
			builder.Property(u => u.NormalizedUserName).HasMaxLength(256);
			builder.Property(u => u.Email).HasMaxLength(256);
			builder.Property(u => u.NormalizedEmail).HasMaxLength(256);

			// The relationships builderetween User and other entity types
			// Note that these relationships are configured with no navigation properties

			// Each User can have many UserClaims
			builder.HasMany<AppUserClaim>().WithOne().HasForeignKey(uc => uc.UserId).IsRequired();

			// Each User can have many UserLogins
			builder.HasMany<AppUserLogin>().WithOne().HasForeignKey(ul => ul.UserId).IsRequired();

			// Each User can have many UserTokens
			builder.HasMany<AppUserToken>().WithOne().HasForeignKey(ut => ut.UserId).IsRequired();

			// Each User can have many entries in the UserRole join tabuilderle
			builder.HasMany<AppUserRole>().WithOne().HasForeignKey(ur => ur.UserId).IsRequired();

			var admin = new AppUser
			{
				Id = Guid.Parse("D354D866-CB1B-48C6-B9F6-5D644BA1AD63"),
				UserName = "admin",
				NormalizedUserName = "ADMIN",
				Email = "admin@example.com",
				EmailConfirmed = true,
				NormalizedEmail = "ADMIN@EXAMPLE.COM",
				PhoneNumber = "+905553334422",
				PhoneNumberConfirmed = true,
				FirstName = "Mirza",
				LastName = "Topal",
				SecurityStamp = "F709B724-72BF-45E8-B2F4-EC24CEB0CEE4",
				ConcurrencyStamp = "0E12840D-10A9-4564-96AF-9EBA937DFF89",
				PasswordHash = "AQAAAAIAAYagAAAAENAHmm4gqBMDNraVIprzM5GvQ74SC3r4QtzTL+Dv+0V3zOQ9rqSmNs6djCUrCd0gHw==",
				ImageId = Guid.Parse("35E32589-7554-43A3-9E82-C54FD2C642A0")
			};


			var moderator = new AppUser
			{
				Id = Guid.Parse("C4D39C46-809C-420E-AA69-ABCDA1B198AA"),
				UserName = "moderator",
				NormalizedUserName = "MODERATOR",
				Email = "moderator@example.com",
				EmailConfirmed = true,
				NormalizedEmail = "MODERATOR@EXAMPLE.COM",
				PhoneNumber = "+905553334423",
				PhoneNumberConfirmed = true,
				FirstName = "Ahmet",
				LastName = "Yılmaz",
				SecurityStamp = "D2EAC5DA-02E3-459F-8920-1BFD582E7185",
				ConcurrencyStamp = "0509ADA8-ADBF-486F-9C83-1E709C36F8F4",
				PasswordHash = "AQAAAAIAAYagAAAAENAHmm4gqBMDNraVIprzM5GvQ74SC3r4QtzTL+Dv+0V3zOQ9rqSmNs6djCUrCd0gHw==",
				ImageId = Guid.Parse("35E32589-7554-43A3-9E82-C54FD2C642A0")
			};


			builder.HasData(admin, moderator);
		}

        /*private string HashPassword(AppUser user, string password)
        {
            return new PasswordHasher<AppUser>().HashPassword(user, password);
        }*/
    }
}
