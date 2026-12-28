using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YoutubeBlog.Entity.Entities;

namespace YoutubeBlog.Data.Mappings
{
    public class FavoriteAuthorMap : IEntityTypeConfiguration<FavoriteAuthor>
    {
        public void Configure(EntityTypeBuilder<FavoriteAuthor> builder)
        {
            builder.HasKey(x => new { x.UserId, x.AuthorId });

            builder.HasOne(x => x.User).WithMany()
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Author).WithMany()
                .HasForeignKey(x => x.AuthorId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
