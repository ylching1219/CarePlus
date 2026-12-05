using CarePlus.API.Data;
using CarePlus.API.Models.User.Staff;
using CarePlus.API.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace CarePlus.API.Repository
{
    public class StaffRepository : IStaffRepository
    {
        private readonly AppDbContext _context;

        public StaffRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<string> CreateStaffAsync(Staff staff)
        {
            await _context.Staffs.AddAsync(staff);
            await _context.SaveChangesAsync();

            return staff.StaffId;
        }

        public async Task<Staff?> GetStaffByUserIdAsync(long id)
        {
            return await _context.Staffs.FirstOrDefaultAsync(s => s.UserId == id);
        }

        public async Task<List<Staff>> GetAllStaffsAsync()
        {
            return await _context.Staffs.Include(s => s.User).ToListAsync();
        }

        public async Task<List<Staff>> GetAllStaffsByAsync(
            Expression<Func<Staff, bool>> predicate)
        {
            return await _context.Staffs.Include(s => s.User).Where(predicate).ToListAsync();
        }

        public async Task<Staff?> GetStaffByIdAsync(string id)
        {
            return await _context.Staffs.Include(s => s.User).FirstOrDefaultAsync(s => s.StaffId == id);
        }

        public Task<bool> LicenseNumberExistsAsync(string role, string licenseNumber, string excludedStaffId)
        {
            return role == "Doctor"
                ? _context.Doctors.AnyAsync(doctor => doctor.StaffId != excludedStaffId && doctor.LicenseNumber == licenseNumber)
                : _context.Pharmacists.AnyAsync(pharmacist => pharmacist.StaffId != excludedStaffId && pharmacist.LicenseNumber == licenseNumber);
        }

        public async Task SaveChangesAsync()
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }

        public async Task<bool> UpdateStaffAsync(Staff staff)
        {
            _context.Staffs.Update(staff);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
