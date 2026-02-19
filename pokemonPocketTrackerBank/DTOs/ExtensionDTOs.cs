namespace pokemonPocketTrackerBank.DTOs
{
    public class ExtensionDTOs
    {
        public class ExtensionCreateDto
        {
            public string Name { get; set; } = string.Empty;
            public int SerieId { get; set; }
        }

        public class ExtensionSearchDto
        {
            public int? Id { get; set; }
            public string? Name { get; set; }
            public int? SerieId { get; set; }
        }

        public class ExtensionUpdateDto
        {
            public string? Name { get; set; }
            public int? SerieId { get; set; }

        }

        public class ExtensionReadDto
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public SerieShortDto? Serie { get; set; }
        }


    }
}
