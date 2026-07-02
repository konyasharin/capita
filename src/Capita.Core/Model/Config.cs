namespace Capita.Core.Model;

/// <summary>Глобальные константы модели (data/config.json) — одинаковы для ВСЕХ сценариев.</summary>
public sealed class Config
{
    /// <summary>Масштаб единицы мощности: 1 построенная единица = CapacityScale базовых линий. Тик умножает на него выпуск/занятость/входы.</summary>
    public int CapacityScale { get; init; }
}
