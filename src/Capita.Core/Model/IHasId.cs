namespace Capita.Core.Model;

/// <summary>
/// Сущность с уникальным строковым id. Нужна, чтобы обобщённо грузить
/// JSON-файлы в словарь по ключу <see cref="Id"/> (см. DataLoader).
/// </summary>
public interface IHasId
{
    /// <summary>Уникальный id (= имя файла данных и основа ключа перевода).</summary>
    string Id { get; }
}
