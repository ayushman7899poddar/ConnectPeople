using ConnectPeople.Data;
using ConnectPeople.Dto;
using ConnectPeople.Entity;
using ConnectPeople.IRepository;
using Microsoft.EntityFrameworkCore;

namespace ConnectPeople.Repository
{
    public class AuthRepository : IAuthRepository
    {
        private readonly ConnectPeopleDbContext _dbContext;

        public AuthRepository(ConnectPeopleDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<User> RegisterUserAsync(User registerData)
        {
            try
            {
                await _dbContext.users.AddAsync(registerData);
                await _dbContext.SaveChangesAsync();
                return registerData;
            }
            catch (Exception ex)
            {
                throw new Exception("Database Error " + ex.Message);
            }
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            try
            {
                var data = await _dbContext.users.FirstOrDefaultAsync(u => u.Id == id && u.IsDeleted == false);
                return data;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error while Fetching User data from database", ex);
            }
        }

        public async Task<User> UpdateUserProfileDataByIdAsync(int id, UpdateUserProfileDto dto)
        {
            try
            {
                var user = await _dbContext.users.FindAsync(id);

                if (user == null)
                {
                    return null;
                }

                // update fields
                user.Name = dto.Name;
                user.Email = dto.Email;
                user.Phone = dto.Phone;

                await _dbContext.SaveChangesAsync();

                return user;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error Fetching While Update User Data in database", ex);
            }
        }

        public async Task<User> DeleteUserByIdAsync(User userData)
        {
            try
            {
                userData.IsDeleted = true;
                _dbContext.users.Update(userData);
                await _dbContext.SaveChangesAsync();

                return userData;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error Fetch While Delete User Data From Database", ex);
            }
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            try
            {
                return await _dbContext.users
                            .FirstOrDefaultAsync(x => x.Email == email && (x.IsDeleted == false || x.IsDeleted == null));
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error Fetch While Fetch User By Email From Database");
            }
        }

        public async Task UpdateUserAsync(User user)
        {
            _dbContext.users.Update(user);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<User?> GetUserByRefreshTokenAsync(string refreshToken)
        {
            return await _dbContext.users.FirstOrDefaultAsync(
                u=> u.RefreshToken == refreshToken && (u.IsDeleted == false || u.IsDeleted==null)
            );
        }

         public async Task<bool> FindUserEmailAsync(string email)
        {
            try
            {
                return await _dbContext.users.AnyAsync(x => x.Email == email);
            }
            catch(Exception ex)
            {
                throw new ApplicationException("error throw while user email is find from database",ex);
            }
        }

        public async Task<bool> FindUserNumber(string number)
        {
            try
            {
                return await _dbContext.users.AnyAsync(x => x.Phone == number);
            }
            catch(Exception ex)
            {
                throw new ApplicationException("error throw while user number is find from database",ex);
            }
        }
        
    }
}
