using ConnectPeople.Data;
using ConnectPeople.Entity;
using ConnectPeople.IRepository;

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
    }
}