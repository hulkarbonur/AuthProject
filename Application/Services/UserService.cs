using Application.DTOs;
using Domain.Enums;
using Infrastruture.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Application.Services;

public class UserService
{
    private readonly AppDbContext _context;

    public UserService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResponse<UserDto>> GetAll(int page, int size)
    {
        var query = _context.Users.AsNoTracking();

        var totalCount = await query.CountAsync();

        var users = await query
            .Skip((page - 1) * size)
            .Take(size)
            .Select(u => new UserDto
            {
                Id = u.Id,
                UserName = u.UserName,
                Email = u.Email
            })
            .ToListAsync();

        return new PagedResponse<UserDto>
        {
            PageNumber = page,
            PageSize = size,
            TotalCount = totalCount,
            Data = users
        };
    }
    public async Task<UserDto> GetById(int id)
    {
        var user = await _context.Users.AsNoTracking()
                       .FirstOrDefaultAsync(u => u.Id == id)
                   ?? throw new Exception("User not found");

        return new UserDto
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email
        };
    }
    
    public async Task<bool> ChangeRole(ChangeRoleDto dto)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(x => x.Id == dto.UserId);

        if (user == null)
            return false;

        // optional: SuperAdmin ni himoya qilish
        if (user.Role == Role.SuperAdmin)
            throw new Exception("SuperAdmin role cannot be changed");

        user.Role = dto.NewRole;

        await _context.SaveChangesAsync();
        return true;
    }
}