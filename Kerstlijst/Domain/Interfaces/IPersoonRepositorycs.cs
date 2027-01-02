using System;
using System.Collections.Generic;
using System.Text;
using Kerstlijst.Domain.Entities;

namespace Kerstlijst.Appliecatie.Interfaces
{
    public interface IPersoonRepository
    {

        public Task<IEnumerable<Persoon>> GetAllPersonenAsync();
        public Task<Persoon> GetPersoonByIdAsync(int id);

        public Task<Persoon> AddPersoonAsync(Persoon persoon);

        public Task<Persoon> UpdatePersoonAsync(Persoon persoon);

    }
}
