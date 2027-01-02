using System;
using System.Collections.Generic;
using System.Text;
using Kerstlijst.Appliecatie.DTO_S;
namespace Kerstlijst.Appliecatie.Interfaces
{
    public interface IPersonService
    {

        public PersonDTO GetPersonById(int id);
        public List<PersonDTO> GetAllPersons();

        public PersonDTO CreatePerson(PersonDTO personDTO);

        public PersonDTO UpdatePerson(int id, PersonDTO personDTO);

    }
}
