using System;
using System.Collections.Generic;
using System.Text;
using Kerstlijst.Appliecatie.DTO_S;
namespace Kerstlijst.Appliecatie.Interfaces
{
    public interface IPersonService
    {

        public Task<PersonDTO> GetPersonById(int id);
        public Task<List<PersonDTO>> GetAllPersons();

        public Task<PersonDTO> CreatePerson(PersonDTO personDTO);

        public Task<PersonDTO> UpdatePerson(int id, PersonDTO personDTO);

    }
}
