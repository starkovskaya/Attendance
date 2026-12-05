using System.Text.Json.Nodes;
namespace Attendance.Front.Services;

public record Field(string Key, string Label, string Type = "text", string? Source = null, string[]? Options = null, bool Optional = false);
public record Section(string Title, string Singular, Field[] Fields);
public static class Catalog
{
    public static readonly Dictionary<string, Section> Sections = new()
    {
        ["groups"] = new("Группы", "группу", [new("name","Название"),new("startYear","Год набора","number"),new("educationLevel","Уровень образования")]),
        ["teachers"] = new("Преподаватели", "преподавателя", [new("lastName","Фамилия"),new("firstName","Имя"),new("middleName","Отчество",Optional:true),new("position","Должность")]),
        ["disciplines"] = new("Дисциплины", "дисциплину", [new("name","Название"),new("code","Код")]),
        ["students"] = new("Студенты", "студента", [new("lastName","Фамилия"),new("firstName","Имя"),new("middleName","Отчество",Optional:true),new("groupId","Группа","select","groups"),new("status","Статус","enum",Options:["Активен","Академический отпуск","Исключён","Переведён"]),new("dateOfEnrollment","Дата зачисления","date"),new("dateOfExpulsion","Дата выбытия","date",Optional:true)]),
        ["coursegroupassignments"] = new("Учебные назначения", "назначение", [new("groupId","Группа","select","groups"),new("disciplineId","Дисциплина","select","disciplines"),new("mainTeacherId","Преподаватель","select","teachers"),new("semester","Семестр","number")]),
        ["classsessions"] = new("Занятия", "занятие", [new("courseGroupAssignmentId","Дисциплина и группа","select","coursegroupassignments"),new("plannedDateTime","Дата и время","datetime-local"),new("durationMinutes","Длительность, мин","number"),new("room","Аудитория"),new("sessionType","Тип занятия","enum",Options:["Лекция","Практика","Лабораторная","Семинар"]),new("isHeld","Занятие проведено","bool"),new("actualDateTime","Фактическое начало","datetime-local",Optional:true)]),
        ["teacherreplacements"] = new("Замены преподавателей", "замену", [new("classSessionId","Занятие","select","classsessions"),new("originalTeacherId","Основной преподаватель","select","teachers"),new("replacementTeacherId","Заменяющий преподаватель","select","teachers"),new("reason","Причина")])
    };
    public static int Id(JsonObject item, string key = "id") => item[key]?.GetValue<int>() ?? 0;
    public static string Text(JsonObject item, string key) => item[key]?.ToString() ?? "";
    public static string Label(string source, JsonObject item, Dictionary<string,List<JsonObject>> lists)
    {
        string Find(string list, int id) => lists.TryGetValue(list,out var rows) && rows.FirstOrDefault(x=>Id(x)==id) is {} row ? Label(list,row,lists) : "—";
        return source switch
        {
            "students" or "teachers" => $"{Text(item,"lastName")} {Text(item,"firstName")} {Text(item,"middleName")}".Trim(),
            "coursegroupassignments" => $"{Find("groups",Id(item,"groupId"))} · {Find("disciplines",Id(item,"disciplineId"))} · {Find("teachers",Id(item,"mainTeacherId"))}",
            "classsessions" => $"{(DateTime.TryParse(Text(item,"plannedDateTime"),out var date)?date.ToString("dd.MM HH:mm"):"—")} · {Find("coursegroupassignments",Id(item,"courseGroupAssignmentId"))}",
            _ => Text(item,"name")
        };
    }
}
