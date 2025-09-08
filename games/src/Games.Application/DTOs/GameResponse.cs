using Shared.Contracts.Responses;
using System;
using System.Collections.Generic;

namespace Games.Application.DTOs
{
    public class GameResponse : BaseResponse
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal Rating { get; set; }
        public string Developer { get; set; }
        public string IndicatedAgeRating { get; set; }
        public decimal HourPlayed { get; set; }
        public string ImageUrl { get; set; }
        public List<string> Genres { get; set; } = new List<string>();
    }
}
