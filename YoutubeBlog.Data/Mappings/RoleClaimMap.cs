using Microsoft.EntityFrameworkCore;
using YoutubeBlog.Entity.Entities;

namespace YoutubeBlog.Data.Mappings
{
    public class RoleClaimMap : IEntityTypeConfiguration<AppRoleClaim>
	{
		public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<AppRoleClaim> builder)
		{
			builder.HasKey(rc => rc.Id);
			builder.ToTable("AspNetRoleClaims");
		}
	}
}
