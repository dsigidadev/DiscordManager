namespace HackerSpace.ServerManager.Domain.Utils;

public class Period
{
    public DateTime? Start { get; set; }
    public DateTime? End { get; set; }

    public Period()
    {
    }

    public Period(DateTime? start, DateTime? end)
    {
        Start = start;
        End = end;
    }

    // Проверка, является ли период валидным (Start раньше End)
    public bool IsValid()
    {
        if (Start.HasValue && End.HasValue) return Start <= End;
        return true; // Если одно из значений null, период считается валидным
    }

    // Проверка, содержит ли период определенную дату
    public bool Contains(DateTime date)
    {
        return (!Start.HasValue || Start <= date) && (!End.HasValue || date <= End);
    }

    // Проверка на пересечение двух периодов
    public bool OverlapsWith(Period other)
    {
        if (Start.HasValue && other.End.HasValue && Start > other.End)
            return false;
        if (End.HasValue && other.Start.HasValue && End < other.Start)
            return false;
        return true;
    }

    public override string ToString()
    {
        return $"Period: {Start?.ToString() ?? "No start"} - {End?.ToString() ?? "No end"}";
    }
}