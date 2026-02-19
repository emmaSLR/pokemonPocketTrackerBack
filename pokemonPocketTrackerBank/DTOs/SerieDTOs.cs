namespace pokemonPocketTrackerBank.DTOs
{
    public class SerieCreateDto
    {
        public string Name { get; set; } = string.Empty;
    }

    public class SerieSearchDto
    {
        public int? Id { get; set; }
        public string? Name { get; set; }
    }

    public class SerieUpdateDto
    {
        public string Name { get; set; }
    }

    public class SerieShortDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }


}
