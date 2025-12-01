
using DotNetTask.Models;
using DotNetTask.Repositories;

namespace DotNetTask.Services
{
    public class PatientService: IPatientService
    {
        private readonly IPatientRepository _repo;

        public PatientService(IPatientRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Patient>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<Patient?> GetByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<Patient> CreateAsync(Patient patient)
        {
            return await _repo.AddAsync(patient);
        }

        public async Task<Patient?> UpdateAsync(int id, Patient patient)
        {
            patient.Id = id;   
            return await _repo.UpdateAsync(patient);
        }
    }
}
