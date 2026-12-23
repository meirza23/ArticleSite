using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YoutubeBlog.Entity.Entities;

namespace YoutubeBlog.Data.Mappings
{
	public class ImageMap : IEntityTypeConfiguration<Image>
	{
		public void Configure(EntityTypeBuilder<Image> builder)
		{
			builder.HasData(new Image
			{
				Id = Guid.Parse("35E32589-7554-43A3-9E82-C54FD2C642A0"),
				FileName = "images/test1",
				FileType = "jpg",
				CreatedDate = DateTime.Parse("2026-01-01 00:00:00"),
				CreatedBy = "Ressam",
				IsDeleted = false,
			});
		}
	}
}