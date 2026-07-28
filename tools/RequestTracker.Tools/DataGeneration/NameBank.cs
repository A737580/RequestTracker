using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestTracker.Tools.DataGeneration;

public static class NameBank
{
    public static readonly string[] FirstNames =
        { "Иван", "Петр", "Сергей", "Алексей", "Максим", "Дмитрий", "Андрей", "Николай", "Ольга", "Мария", "Анна", "Елена", "Татьяна", "Ирина", "Наталья" };

    public static readonly string[] LastNames =
        { "Иванов", "Петров", "Сидоров", "Кузнецов", "Смирнов", "Попов", "Волков", "Соколов", "Морозов", "Новиков", "Федоров", "Михайлов" };

    public static readonly string[] Departments =
        { "IT-отдел", "Бухгалтерия", "HR", "Юридический отдел", "Отдел продаж", "Маркетинг", "Логистика", "Служба поддержки", "Производство", "Аналитика" };

    public static readonly string[] Positions =
        { "Специалист", "Старший специалист", "Ведущий специалист", "Руководитель отдела", "Аналитик", "Разработчик", "Тестировщик", "Менеджер" };
}