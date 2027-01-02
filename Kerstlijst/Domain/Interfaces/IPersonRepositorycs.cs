using System;
using System.Collections.Generic;
using System.Text;
using Kerstlijst.Domain.Entities;

namespace Kerstlijst.Appliecatie.Interfaces
{
    public interface IPersoonRepository
    {

        public Task<IEnumerable<Person>> GetAllAsAsync();
        public Task<Person?> GetByIdAsync(int id);

        public Task<Person> AddAsync(Person persoon);

        public Task<Person> UpdateAsync(Person persoon);

    }
}
