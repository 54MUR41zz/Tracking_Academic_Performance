using StudentPerformance.Enums;

namespace StudentPerformance.Infrastructure;

public static class EnumDescriptionProvider
{
    private static readonly Dictionary<Enum, string> Titles = new()
    {
        [AssessmentType.Exam] = "Экзамен",
        [AssessmentType.Credit] = "Зачёт",
        [AssessmentType.CourseWork] = "Курсовая работа",
        [LessonTypes.None] = "Не указано",
        [LessonTypes.Lecture] = "Лекции",
        [LessonTypes.Practice] = "Практические занятия",
        [LessonTypes.Laboratory] = "Лабораторные работы"
    };

    public static string GetDescription(Enum value)
    {
        Type enumType = value.GetType();
        bool isFlagsEnum = enumType.IsDefined(typeof(FlagsAttribute), false);

        if (!isFlagsEnum || Convert.ToInt64(value) == 0)
        {
            return GetTitle(value);
        }

        IEnumerable<string> titles = Enum.GetValues(enumType)
            .Cast<Enum>()
            .Where(member => Convert.ToInt64(member) != 0 && value.HasFlag(member))
            .Select(GetTitle);

        return string.Join(", ", titles);
    }

    private static string GetTitle(Enum member)
    {
        return Titles.GetValueOrDefault(member, member.ToString());
    }
}
