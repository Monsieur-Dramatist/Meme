namespace Shared
{
    /// <summary>
    /// Объект передачи данных (DTO) для мема.
    /// </summary>
    public class MemeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public bool IsActual { get; set; }
    }
}
