using Microsoft.EntityFrameworkCore;
using PractLibrary.DTOs;
using PractLibrary.Contexts;
using PractLibrary.Models;
using System.ComponentModel.DataAnnotations;

namespace PractLibrary.Services
{
    public class UserService(
        PractWorkDbContext practWorkDbContext,
        DataValidator dataValidator,
        PasswordHasher passwordHasher,
        DataAvailabilityChecker dataAvailabilityChecker
            )
    {
        public async Task<int> GetUsersCountAsync()
            => await practWorkDbContext.Users.CountAsync();

        public async Task<List<UserDto>?> GetUserDtosAsync(
            int pageNumber,
            int pageSize,
            string? filter = "",
            string? sortBy = "Login",
            bool isDesc = false
            )
        {
            var users = practWorkDbContext.Users
                .Where(u => u.FirstName.Contains(filter)
                    || u.Login.Contains(filter)
                    || u.Role.Name.Contains(filter))
                .Select(u => new UserDto
                {
                    FirstName = u.FirstName,
                    Login = u.Login,
                    UserRole = u.Role.Name
                });

            users = sortBy switch
            {
                "Role" => isDesc
                    ? users.OrderByDescending(u => u.UserRole)
                    : users.OrderBy(u => u.UserRole),

                "Name" => isDesc
                    ? users.OrderByDescending(u => u.FirstName)
                    : users.OrderBy(u => u.FirstName),

                _ => isDesc
                    ? users.OrderByDescending(u => u.Login)
                    : users.OrderBy(u => u.Login),

            };

            return await users
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
        public async Task<UserDetailsDto?> GetUserDetailsDtoAsync(int userId)
            => await practWorkDbContext.Users
                .Include(u => u.Role)
                .Where(u => u.Id == userId)
                .Select(u => new UserDetailsDto
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Login = u.Login,
                    Email = u.Email,
                    PhoneNumber = u.PhoneNumber,
                    UserRole = u.Role.Name
                }).FirstOrDefaultAsync();

        public async Task AddUserAsync(CreateUserDto createUserDto)
        {
            if (createUserDto is null)
                throw new Exception("Данные пользователя не указаны");

            var roleExists = await practWorkDbContext.Roles.AnyAsync(r => r.Id == createUserDto.RoleId);
            if (!roleExists)
                throw new Exception("Такой роли не сущетвует");

            var vaildateUserData = dataValidator.CheckUserDataValidationAsync(
                createUserDto.Login,
                createUserDto.Email,
                createUserDto.PhoneNumber,
                createUserDto.Password);

            if (!vaildateUserData.isValid)
                throw new ValidationException(vaildateUserData.error);

            var (isAvailable, error) = await dataAvailabilityChecker.CheckUserDataAvailabilityAsync(
                createUserDto.Login,
                createUserDto.Email,
                createUserDto.PhoneNumber);

            if (!isAvailable)
                throw new Exception(error);


            var passwordHash = passwordHasher.PasswordHashing(createUserDto.Password);

            var newUser = new User
            {
                FirstName = createUserDto.FirstName,
                LastName = createUserDto.LastName,
                Email = createUserDto.Email,
                Login = createUserDto.Login,
                PhoneNumber = createUserDto.PhoneNumber,
                PasswordHash = passwordHash,
                RoleId = createUserDto.RoleId
            };

            await practWorkDbContext.Users.AddAsync(newUser);
            await practWorkDbContext.SaveChangesAsync();
        }

        public async Task UpdateUserAsync(int userId, UpdateUserDto updateUserDto, string password)
        {
            ArgumentNullException.ThrowIfNull(updateUserDto);

            var user = await practWorkDbContext.Users.FirstOrDefaultAsync(u => u.Id == userId)
                ?? throw new ArgumentNullException("Пользователь не найден");

            ArgumentNullException.ThrowIfNull(password);

            if (!passwordHasher.PasswordVerification(password, user.PasswordHash))
                throw new Exception("Неверный пароль");


            var roleExists = await practWorkDbContext.Roles.AnyAsync(r => r.Id == updateUserDto.RoleId);
            if (!roleExists)
                throw new Exception("Такой роли не существует");

            var vaildateUserData = dataValidator.CheckUserDataValidationAsync(
                updateUserDto.Login,
                updateUserDto.Email,
                updateUserDto.PhoneNumber);

            if (!vaildateUserData.isValid)
                throw new ValidationException(vaildateUserData.error);

            var (isAvailable, error) = await dataAvailabilityChecker.CheckUserDataAvailabilityAsync(
                updateUserDto.Login,
                updateUserDto.Email,
                updateUserDto.PhoneNumber,
                userId);

            if (!isAvailable)
                throw new Exception(error);

            if(updateUserDto.FirstName != null)
                user.FirstName = updateUserDto.FirstName;
            if(updateUserDto.LastName != null)
                user.LastName = updateUserDto.LastName;

            user.Login = updateUserDto.Login;
            user.Email = updateUserDto.Email;
            user.PhoneNumber = updateUserDto.PhoneNumber;
            user.RoleId = updateUserDto.RoleId;

            await practWorkDbContext.SaveChangesAsync();
        }

        public async Task DeleteUserAsync(int userId)
        {
            var user = await practWorkDbContext.Users.FirstOrDefaultAsync(u => u.Id == userId)
                ?? throw new Exception("Пользователь не найден");

            practWorkDbContext.Users.Remove(user);
            await practWorkDbContext.SaveChangesAsync();
        }
    }
}
