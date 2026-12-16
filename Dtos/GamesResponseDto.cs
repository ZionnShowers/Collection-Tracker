using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.dtos
{
    public class GamesResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Console { get; set; } = string.Empty;
        public int TimesPlayed { get; set; }
        public bool PlayedToday { get; set; }
    }
}