using CarePlus.API.Data;
using CarePlus.API.DTO.StaffDTO;
using CarePlus.API.DTO.UserDTO;
using CarePlus.API.Models.Patient;
using CarePlus.API.Models.User.Staff;
using CarePlus.API.Models.User.Staff.Doctor;
using CarePlus.API.Models.User.Staff.Pharmacist;
using CarePlus.API.Repository.Interface;
using CarePlus.API.Services.CounterServices.Interface;
using CarePlus.API.Services.StaffService.Interface;
using CarePlus.API.Services.UserServices.Interface;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace CarePlus.API.Services.StaffService
{
    public class StaffServices : IStaffServices
    {
        private readonly IStaffRepository _staffRepo;
        private readonly IUserServices _userService;
        private readonly ICounterServices _counterService;

        public StaffServices(
           IStaffRepository staffRepo,
           IUserServices userServices,
           ICounterServices counterService)
        {
            _staffRepo = staffRepo;
            _userService = userServices;
            _counterService = counterService;
        }
        public async Task<ApiResponse<object>> RegisterStaffAsync(StaffRegisterRequest request)
        {
            try 
            { 
                var errors = await _userService.ValidateUserAsync(request);

                if(request.Role != "Pharmacist" && request.Role !="Doctor" &&  request.Role != "Admin")
                {
                    errors.Add("Invalid staff role.");
                }


                if (errors.Count > 0)
                {
                    return ApiResponse<object>.Fail("Validation failed.", 400, errors);
                }

                var userResponse = await _userService.RegisterUserAsync(request);

                if (!userResponse.IsSuccess)
                {
                    return userResponse;
                }

                var createUser = userResponse.Data as UserRegisterResponse;
                if (createUser == null)
                {
                    return ApiResponse<object>.Fail("Invalid user response", 500);
                }

                var createStaff = new Staff
                {
                    StaffId = await _counterService.GenerateNextIdAsync("StaffId"),
                    UserId = createUser.UserId,
                    Role = request.Role,
                };

                var staffId = await _staffRepo.CreateStaffAsync(createStaff);
                await _userService.EnsureAppSettingAsync(createUser.UserId, true);

                return ApiResponse<object>.Ok(new StaffRegisterResponse { 
                    StaffId = staffId,
                    UserId = createUser.UserId,
                    Name = request.Name,
                });
            } 
            catch (Exception)
            {
                return ApiResponse<object>.Fail("An unexpected error occurred.", 500);
            }
        }

        public async Task<ApiResponse<object>> RetrieveAllStaffAsync()
        {
            try 
            {
                List<Staff> staffs = await _staffRepo.GetAllStaffsAsync();

                if (staffs.Count > 0)
                {
                    var result = staffs.Select(staff => new StaffRetrieveResponse
                    {
                        StaffId = staff.StaffId,
                        Role = staff.Role,
                        UserId = staff.UserId,
                        Username = staff.User.Username,
                        Name = staff.User.Name ?? string.Empty,
                        Email = staff.User.Email,
                        Phone = staff.User.Phone ?? string.Empty,
                        Status = staff.User.Status ?? string.Empty,
                    }).ToList();

                    return ApiResponse<object>.Ok(result);
                }

                return ApiResponse<object>.Fail("No staff found", 404);
            }
            catch (Exception)
            {
                return ApiResponse<object>.Fail("An unexpected error occurred.", 500);
            }
        }

        public async Task<ApiResponse<object>> RetrieveStaffByIdAsync(string id)
        {
            try
            {
                var staff = await _staffRepo.GetStaffByIdAsync(id);
                if (staff != null)
                {
                    var result = new StaffRetrieveResponse
                    {
                        StaffId = staff.StaffId,
                        Role = staff.Role,
                        UserId = staff.UserId,
                        Username = staff.User.Username,
                        Name = staff.User.Name ?? string.Empty,
                        Email = staff.User.Email,
                        Phone = staff.User.Phone ?? string.Empty,
                        Status = staff.User.Status ?? string.Empty,
                    };

                    return ApiResponse<object>.Ok(result);
                }

                return ApiResponse<object>.Fail("No staff found", 404);
            }
            catch (Exception)
            {
                return ApiResponse<object>.Fail("An unexpected error occurred.", 500);
            }
        }

        public async Task<ApiResponse<object>> RetrieveStaffByRoleAsync(string role)
        {
            try
            {
                List<Staff> staffs = await _staffRepo.GetAllStaffsByAsync(s => s.Role == role);

                if (staffs.Count > 0)
                {
                    var result = staffs.Select(staff => new StaffRetrieveResponse
                    {
                        StaffId = staff.StaffId,
                        Role = staff.Role,
                        UserId = staff.UserId,
                        Username = staff.User.Username,
                        Name = staff.User.Name ?? string.Empty,
                        Email = staff.User.Email,
                        Phone = staff.User.Phone ?? string.Empty,
                        Status = staff.User.Status ?? string.Empty,
                    }).ToList();

                    return ApiResponse<object>.Ok(result);
                }

                return ApiResponse<object>.Fail($"No staff found in this {role}", 404);
            }
            catch (Exception)
            {
                return ApiResponse<object>.Fail("An unexpected error occurred.", 500);
            }
        }

        public async Task<ApiResponse<object>> UpdateStaffAsync(StaffUpdateRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.StaffId))
                    return ApiResponse<object>.Fail("Staff ID is required.", 400);

                var staff = await _staffRepo.GetStaffByIdAsync(request.StaffId.Trim());

                if (staff == null)
                {
                    return ApiResponse<object>.Fail("Staff not found", 404);
                }

                if (request.Role != null && request.Role.Trim() != staff.Role)
                    return ApiResponse<object>.Fail("An existing staff member's role cannot be changed.", 400);

                var name = request.Name?.Trim();
                var phone = request.Phone?.Trim();
                var status = request.Status?.Trim();
                var license = request.LicenseNumber?.Trim();
                var specialization = request.Specialization?.Trim();
                var qualification = request.Qualification?.Trim();
                var certification = request.Certification?.Trim();

                if (name != null && (name.Length < 3 || name.Length > 100))
                    return ApiResponse<object>.Fail("Name must be between 3 and 100 characters.", 400);
                if (phone?.Length > 20)
                    return ApiResponse<object>.Fail("Phone number cannot exceed 20 characters.", 400);
                if (status != null && status != "Active" && status != "Inactive" && status != "Suspended")
                    return ApiResponse<object>.Fail("Invalid status input.", 400);

                var hasProfessionalDetails = license != null || specialization != null || qualification != null
                    || certification != null || request.YearsOfExperience != null;
                if (hasProfessionalDetails && staff is not Doctor && staff is not Pharmacist)
                    return ApiResponse<object>.Fail("Professional details require a Doctor or Pharmacist profile.", 400);
                if (staff is Doctor && certification != null)
                    return ApiResponse<object>.Fail("Certification is only available for Pharmacists.", 400);
                if (staff is Pharmacist && specialization != null)
                    return ApiResponse<object>.Fail("Specialization is only available for Doctors.", 400);
                if (license != null && (license.Length == 0 || license.Length > 50))
                    return ApiResponse<object>.Fail("License number is required and cannot exceed 50 characters.", 400);
                if (specialization != null && (specialization.Length == 0 || specialization.Length > 100))
                    return ApiResponse<object>.Fail("Specialization is required and cannot exceed 100 characters.", 400);
                if (qualification != null && (qualification.Length == 0 || qualification.Length > 150))
                    return ApiResponse<object>.Fail("Qualification is required and cannot exceed 150 characters.", 400);
                if (certification?.Length > 150)
                    return ApiResponse<object>.Fail("Certification cannot exceed 150 characters.", 400);
                if (request.YearsOfExperience is < 0 or > 80)
                    return ApiResponse<object>.Fail("Years of experience must be between 0 and 80.", 400);
                if (license != null && await _staffRepo.LicenseNumberExistsAsync(staff.Role, license, staff.StaffId))
                    return ApiResponse<object>.Fail("License number already belongs to another staff member.", 409);

                if (name != null) staff.User.Name = name;
                if (!string.IsNullOrWhiteSpace(phone)) staff.User.Phone = phone;
                if (status != null) staff.User.Status = status;
                if (staff is Doctor doctor)
                {
                    if (license != null) doctor.LicenseNumber = license;
                    if (specialization != null) doctor.Specialization = specialization;
                    if (qualification != null) doctor.Qualification = qualification;
                    if (request.YearsOfExperience != null) doctor.YearsOfExperience = request.YearsOfExperience.Value;
                }
                if (staff is Pharmacist pharmacist)
                {
                    if (license != null) pharmacist.LicenseNumber = license;
                    if (qualification != null) pharmacist.Qualification = qualification;
                    if (certification != null) pharmacist.Certification = certification.Length == 0 ? null : certification;
                    if (request.YearsOfExperience != null) pharmacist.YearsOfExperience = request.YearsOfExperience.Value;
                }

                await _staffRepo.SaveChangesAsync();

                return ApiResponse<object>.Ok(null);
            }
            catch (DbUpdateException exception) when (exception.InnerException is MySqlException { Number: 1062 })
            {
                return ApiResponse<object>.Fail("License number or phone number already belongs to another account.", 409);
            }
            catch (Exception)
            {
                return ApiResponse<object>.Fail("An unexpected error occurred.", 500);
            }
        }
    }
}
