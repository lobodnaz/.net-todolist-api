using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ToDoList.Core.Models;
using ToDoList.DataAccess.Entities;

namespace ToDoList.DataAccess.Configurations
{
    public class TaskConfigurations : IEntityTypeConfiguration<TaskEntity>
    {
        public void Configure(EntityTypeBuilder<TaskEntity> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Title)
                .HasMaxLength(TaskItem.MAX_TITLE_LENGTH)
                .IsRequired();

            builder.Property(t => t.Description)
                .HasMaxLength(TaskItem.MAX_DESCRIPTION_LENGTH);

            builder.Property(t => t.IsCompleted)
                .IsRequired();

            builder.Property(t => t.LastTimeModified)
                .IsRequired();
        }
    }
}
