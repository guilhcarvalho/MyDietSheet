using MyDietSheet.API.DTO;
using MyDietSheet.API.Models;
using MyDietSheet.API.Repositories;

namespace MyDietSheet.API.Services;

public class UserService(UserRepository userRepository)
{
    private readonly UserRepository _userRepository = userRepository;

    public async Task<ICollection<User>> ListAsync()
    {
        ICollection<User> response = await _userRepository.ListAsync();

        return response;
    }

    public async Task<User> UserRegisterAsync(UserRegisterAsyncIn dto)
    // Valida a lógica de negócios para Registro(Cadastro) de novos usuários.
    {
        if (await _userRepository.EmailExistsAsync(dto.Email))
            throw new InvalidOperationException("Email já cadastrado.");

        if (await _userRepository.UsernameExistsAsync(dto.Username))
            throw new InvalidOperationException("Username já cadastrado.");

        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            PasswordHash = dto.Password,
        };

        await _userRepository.UserRegisterAsync(user);

        return user;
    }

    internal async Task<User> UserRegisterAsync(User user)
    {
        throw new NotImplementedException();
    }

    /*
    public async Task UserDeleteAsync(int id)
    
    // Service que valida UserDeleteAsync(Função para deletar
    // uma conta(User) do banco de dados. Essa função só pode ser
    // chamada pelo próprio usuário dono da conta.).
    
    {
        await _userRepository.UserDeleteAsync(id);
    }
    */
}
