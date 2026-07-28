using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RequestTracker.Domain.Requests;

namespace RequestTracker.Infrastructure.Persistence.Configurations;

public class RequestConfiguration : IEntityTypeConfiguration<Request>
{
    public void Configure(EntityTypeBuilder<Request> builder)
    {
        builder.ToTable("Requests");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Number).HasMaxLength(20).IsRequired();
        builder.HasIndex(r => r.Number).IsUnique();

        builder.Property(r => r.Description).HasMaxLength(2000).IsRequired();

        builder.Property(r => r.DueDate)
            .HasConversion(d => d.ToDateTime(TimeOnly.MinValue), d => DateOnly.FromDateTime(d))
            .HasColumnType("date");

        builder.Property(r => r.Status)
            .HasConversion<int>();

        builder.HasOne<Domain.Employees.Employee>()
            .WithMany()
            .HasForeignKey(r => r.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Domain.Employees.Employee>()
            .WithMany()
            .HasForeignKey(r => r.AssigneeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Ключевой индекс под запрос: "просроченные заявки конкретного исполнителя
        // в статусе В работе, отсортированные по сроку выполнения".
        // Составной индекс покрывает WHERE (AssigneeId, Status) + ORDER BY (DueDate)
        // без отдельной сортировки (индекс уже упорядочен по DueDate внутри группы).
        builder.HasIndex(r => new { r.AssigneeId, r.Status, r.DueDate })
            .HasDatabaseName("IX_Requests_Assignee_Status_DueDate");

        // отдельный индекс для фильтра по статусу без привязки к исполнителю
        builder.HasIndex(r => r.Status);
    }
}