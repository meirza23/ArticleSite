using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YoutubeBlog.Entity.Entities;

namespace YoutubeBlog.Data.Mappings
{
	public class ArticleMap : IEntityTypeConfiguration<Article>
	{
		public void Configure(EntityTypeBuilder<Article> builder)
		{
			var categoryId = Guid.Parse("B0F2DB1E-3320-405F-B3BB-98B5C0A449DC");
			var imageId = Guid.Parse("35E32589-7554-43A3-9E82-C54FD2C642A0");
			var createdDate = DateTime.Parse("2026-01-01 00:00:00");

			builder.HasData(
				new Article
				{
					Id = Guid.Parse("6DE149D9-3842-4152-978E-87F69931B8B3"),
					Title = "ASP.NET Core Deneme Makalesi 1",
					Content = "Deneme Deneme Deneme Deneme Deneme",
					ViewCount = 15,
					ImageId = imageId,
					CategoryId = categoryId,
					CreatedBy = "Admin",
					CreatedDate = createdDate,
					IsDeleted = false,
                    UserId = Guid.Parse("C4D39C46-809C-420E-AA69-ABCDA1B198AA")
                },
				new Article
				{
					Id = Guid.Parse("3B9A0A67-BFC7-4951-BE0C-267CB7E66D55"),
					Title = "ASP.NET Core Deneme Makalesi 2",
					Content = "Deneme Deneme Deneme Deneme Deneme Deneme Deneme",
					ViewCount = 15,
					ImageId = imageId,
					CategoryId = categoryId,
					CreatedBy = "Admin",
					CreatedDate = createdDate,
					IsDeleted = false,
                    UserId = Guid.Parse("C4D39C46-809C-420E-AA69-ABCDA1B198AA")
                },
				new Article
				{
					Id = Guid.Parse("E0CFEE5F-3956-4BDC-B572-3496CC37367E"),
					Title = "ASP.NET Core Deneme Makalesi 3",
					Content = "Deneme Deneme Deneme  Deneme Deneme Deneme Deneme Deneme Deneme",
					ViewCount = 15,
					ImageId = imageId,
					CategoryId = categoryId,
					CreatedBy = "Admin",
					CreatedDate = createdDate,
					IsDeleted = false,
                    UserId = Guid.Parse("D354D866-CB1B-48C6-B9F6-5D644BA1AD63"),
                    
                }
			);
		}
	}
}