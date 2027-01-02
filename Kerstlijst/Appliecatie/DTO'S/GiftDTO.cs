using System;
using System.Collections.Generic;
using System.Text;

namespace Kerstlijst.Appliecatie.DTO_S
{
    public class GiftDTO
    {

            public int Id { get; set; }

            public string? Title { get; set; }

            public string? Description { get; set; }

            public string? ImageUrl { get; set; }

            public decimal? Price { get; set; }

            public int? PersoonId { get; set; }

        
    }
}
