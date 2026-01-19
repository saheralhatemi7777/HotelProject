using Hotel.Application.DTOs.UsersDtos;
using Hotel.Application.DTOs.UsersDtos.FilteringDataDto;
using Hotel.Application.Intarface.Reposetory;
using Hotel.Domen.Entitys;
using Hotel.Infstructior.Data;
using Hotel.Infstructior.Reposetory;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

public class UserReposetory : GenarcReposetory<Users>, IUserReposetory
{
    private readonly ApplicationDBContext _dbContext;

    public UserReposetory(ApplicationDBContext context) : base(context)
    {
        _dbContext = context;
    }

    public async Task<IEnumerable<ShowUsersDto>> FilteringUsersData(FilterUsersData filter)
    {
        var query = _context.Users.AsQueryable();

        if (!string.IsNullOrEmpty(filter.Name))
            query = query.Where(u => u.Name.Contains(filter.Name));

        if (!string.IsNullOrEmpty(filter.LastName))
            query = query.Where(u =>u.LastName.StartsWith(filter.LastName));

        if (!string.IsNullOrEmpty(filter.Address))
            query = query.Where(u => u.Address.Contains(filter.Address));

        if (!string.IsNullOrEmpty(filter.Phone))
            query = query.Where(u => u.Phone.Contains(filter.Phone));

        if (filter.Salary.HasValue)
            query = query.Where(u => u.Salary==filter.Salary);

        if (!string.IsNullOrEmpty(filter.Department))
            query = query.Where(u => u.Department.Contains(filter.Department));


        return await query.Select(u => new ShowUsersDto
        {
            UsersId = u.UsersId,
            Name = u.Name,
            LastName = u.LastName,
            Email = u.Email,
            Phone = u.Phone,
            Address = u.Address,
            Password = u.PasswordHash,
            Role = u.Role.ToString(),
            Salary = u.Salary,
            Department = u.Department,
            UserImage = u.UserImage
        }).ToListAsync();

    }



    public async Task<Users?> GetDeteilsUsersByName(string Name)
    {
        var query =  _context.Users.AsQueryable();
            if(!string.IsNullOrEmpty(Name))
            {
              query = query.Where(u=>u.Name.Contains(Name));
            }

        return await query.Select(u => new Users
        {
            UsersId = u.UsersId,
            Name = u.Name,
            LastName = u.LastName,
            Email = u.Email,
            Phone = u.Phone,
            Address = u.Address,
            PasswordHash = u.PasswordHash,
            Role = u.Role,
            Salary = u.Salary,
            Department = u.Department,
            UserImage = u.UserImage
        }).FirstOrDefaultAsync();
    }

   

    public async Task<List<Users>> GetUsersAsync()
    {
        return await _dbContext.Users.ToListAsync();
    }

    public async Task<ShowUsersDto?> GetUsersByIdAsync(Guid userId)
    {
        if (userId == Guid.Empty)
            return null;

        return await _context.Users
            .Where(u => u.UsersId == userId)
            .Select(u => new ShowUsersDto
            {
                UsersId = u.UsersId,
                Name = u.Name,
                LastName = u.LastName,
                Email = u.Email,
                Phone = u.Phone,
                Address = u.Address,
                Password = u.PasswordHash,
                Role = u.Role.ToString(),
                Salary = u.Salary,
                Department = u.Department,
                UserImage = u.UserImage
            })
            .FirstOrDefaultAsync(); // 👈 عنصر واحد فقط
    }

}
