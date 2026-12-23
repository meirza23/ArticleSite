using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YoutubeBlog.Entity.Entities;

namespace YoutubeBlog.Data.Mappings
{
    public class CategoryMap : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasData(new Category
			{
				Id = Guid.Parse("B0F2DB1E-3320-405F-B3BB-98B5C0A449DC"),
				Name = "ASP.NET Core",
				CreatedBy = "Admin",
				CreatedDate = DateTime.Parse("2026-01-01 00:00:00"),
				IsDeleted = false,
			});
        }
    }
}
