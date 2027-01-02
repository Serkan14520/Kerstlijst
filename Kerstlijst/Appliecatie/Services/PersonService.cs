using Kerstlijst.Appliecatie.DTO_S;
using Kerstlijst.Appliecatie.Interfaces;
using Kerstlijst.Domain.Entities;


namespace Kerstlijst.Appliecatie.Services
{
    public class PersonService : IPersonService
    {
        private readonly IPersoonRepository _persoonRepository;


        public PersonService(IPersoonRepository persoonRepository)
        {
            _persoonRepository = persoonRepository;
        }


        public async Task<PersonDTO> GetPersonById(int id)
        {

            Person persoon = await _persoonRepository.GetByIdAsync(id);
            PersonDTO personDTO = new PersonDTO
            {
                Id = persoon.Id,
                FirstName = persoon.FirstName,
                LastName = persoon.LastName,
                DateOfBirth = persoon.DateOfBirth
            };

            return personDTO;

        }
        public async Task<List<PersonDTO>> GetAllPersons()
        {
           IEnumerable<Person> persons = await _persoonRepository.GetAllAsAsync();

            List<PersonDTO> personDTOs = new List<PersonDTO>();

            foreach (Person person in persons)
            {
                personDTOs.Add(new PersonDTO
                {
                    Id = person.Id,
                    FirstName = person.FirstName,
                    LastName = person.LastName,
                    DateOfBirth = person.DateOfBirth
                });
            }

            return personDTOs;
        }

        public async Task<PersonDTO> CreatePerson(PersonDTO personDTO)
        {
            Person person = new Person
            {
                FirstName = personDTO.FirstName,
                LastName = personDTO.LastName,
                DateOfBirth = personDTO.DateOfBirth
            };

            Person createdPerson = await _persoonRepository.AddAsync(person);

            return new PersonDTO
            {
                Id = createdPerson.Id,
                FirstName = createdPerson.FirstName,
                LastName = createdPerson.LastName,
                DateOfBirth = createdPerson.DateOfBirth
            };
        }
        public async Task<PersonDTO> UpdatePerson(int id, PersonDTO personDTO)
        {
            Person person = new Person
            {
                Id = id,
                FirstName = personDTO.FirstName,
                LastName = personDTO.LastName,
                DateOfBirth = personDTO.DateOfBirth
            }; await _persoonRepository.UpdateAsync(person);
            return personDTO;
        }
    }
}
