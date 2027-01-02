using System;
using System.Collections.Generic;
using System.Text;

namespace Kerstlijst.Domain.Entities
{
    public class Persoon
    {

        public int Id { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public DateTime DateOfBirth { get; set; }

    }
}
