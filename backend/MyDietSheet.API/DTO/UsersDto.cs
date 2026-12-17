namespace MyDietSheet.API.DTO;

public record UserRegisterAsyncIn
    // Construtor DTO de entrada em UserRegisterAsync
    (
    string Username, string Email, string Password
    );

public record UserRegisterAsyncOut
    // Construtor DTO de saída em UserRegisterAsync
    (
    string Username, string Email
    );
