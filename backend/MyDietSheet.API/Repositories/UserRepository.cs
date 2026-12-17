using Microsoft.EntityFrameworkCore;
using MyDietSheet.API.Data;
using MyDietSheet.API.Models;

namespace MyDietSheet.API.Repositories;

public class UserRepository(MyDietSheetContext context)
{
    private readonly MyDietSheetContext _context = context;

    public async Task<ICollection<User>> ListAsync()
    {
        ICollection<User> response = await _context.Users.ToListAsync();

        return response;
    }

    public async Task<bool> EmailExistsAsync(string email) =>
        await _context.Users.AnyAsync(u => u.Email == email);

    public async Task<bool> UsernameExistsAsync(string username) =>
        await _context.Users.AnyAsync(u => u.Username == username);

    public async Task<User> UserRegisterAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
        return user;
    }

    /*
    internal async Task UserDeleteAsync(int id)
    
    // Repository que acessa e executa os dados de UserDeleteAsync no banco de dados
    // após serem validados pelo Service.
    
    {
        User? dbRecord = await GetById(id) 
            ?? throw new KeyNotFoundException("Key do not exists on database");

        _context.Users.Remove(dbRecord);

        await _context.SaveChangesAsync();
    }
    */
}
