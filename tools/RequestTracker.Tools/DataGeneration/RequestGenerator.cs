using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestTracker.Tools.DataGeneration;

public record RequestRow(
    long Id, string Number, DateTime CreatedDate, int AuthorId, int AssigneeId,
    string Description, DateOnly DueDate, int Status);

public static class RequestGenerator
{
    // 1=New 2=InProgress 3=Done — соответствует RequestStatus enum в Domain
    public static IEnumerable<RequestRow> Generate(int count, int employeeCount, Random random)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        for (long i = 1; i <= count; i++)
        {
            var createdDate = DateTime.UtcNow.AddDays(-random.Next(0, 730));
            var authorId = random.Next(1, employeeCount + 1);
            var assigneeId = random.Next(1, employeeCount + 1);

            // распределение статусов: 20% New, 35% InProgress, 45% Done —
            // реалистичная картина для "живой" системы, где часть заявок уже закрыта
            var statusRoll = random.NextDouble();
            var status = statusRoll switch
            {
                < 0.20 => 1,
                < 0.55 => 2,
                _ => 3
            };

            // срок выполнения: для InProgress специально даём заметную долю просроченных (~30%),
            // чтобы запрос из задания возвращал не пустой набор
            var dueDate = status == 2 && random.NextDouble() < 0.30
                ? today.AddDays(-random.Next(1, 60))   // просрочена
                : today.AddDays(random.Next(-30, 60)); // в пределах обычного разброса

            yield return new RequestRow(
                Id: i,
                Number: $"REQ-{i:D7}",
                CreatedDate: createdDate,
                AuthorId: authorId,
                AssigneeId: assigneeId,
                Description: $"Заявка №{i}: обращение по стандартному регламенту",
                DueDate: dueDate,
                Status: status);
        }
    }
}