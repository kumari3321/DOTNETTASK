using DotNetTask.Data;
using DotNetTask.Models;
using Microsoft.EntityFrameworkCore;

namespace DotNetTask.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly AppDbContext _context;

        public PatientRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Patient>> GetAllAsync()
        {
            return await _context.Patients.AsNoTracking().ToListAsync();
        }

        public async Task<Patient?> GetByIdAsync(int id)
        {
            return await _context.Patients.FindAsync(id);
        }

        public async Task<Patient> AddAsync(Patient patient)
        {
            patient.CreatedDate = DateTime.UtcNow;

            await _context.Patients.AddAsync(patient);
            await _context.SaveChangesAsync();

            return patient;
        }

        public async Task<Patient?> UpdateAsync(Patient patient)
        {
            var existing = await _context.Patients.FindAsync(patient.Id);
            if (existing == null)
                return null;

            existing.Name = patient.Name ?? existing.Name;
            existing.Age = patient.Age ?? existing.Age;
            existing.Gender = patient.Gender ?? existing.Gender;
            existing.DOB = patient.DOB ?? existing.DOB;
            existing.MobileNo = patient.MobileNo ?? existing.MobileNo;
            existing.Status = patient.Status ?? existing.Status;
            existing.UpdatedDate = DateTime.UtcNow;

            _context.Patients.Update(existing);
            await _context.SaveChangesAsync();

            return existing;
        }
    }
}
