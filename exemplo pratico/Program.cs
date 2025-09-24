//Este exemplo em C# simula um Teste de Integração, que é usado para verificar se dois módulos diferentes de um sistema funcionam corretamente juntos.  
public class Program
{
    public static void Main(string[] args)
    {
        IntegrationTests tests = new IntegrationTests();
        tests.TestLoginIntegration();
    }
}


// Módulo de Usuário  Simula o módulo que acessa o "banco de dados" para buscar informações do usuário.
public class UserRepository
{
    public string GetUserPassword(string username)
    {
        // Simula busca no banco de dados
        if (username == "user1") return "senha123";
        return null;
    }
}

// Módulo de Autenticação Realiza a lógica de autenticação dos usuários (login).
public class AuthService
{
    private UserRepository _userRepository;

    public AuthService(UserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public bool Login(string username, string password)
    {
        string storedPassword = _userRepository.GetUserPassword(username);
        if (storedPassword == null) return false;
        return storedPassword == password;
    }
}

// Teste de Integração Garante que os dois módulos funcionem juntos, como aconteceria em um ambiente real. É essencial para detectar erros de comunicação entre os componentes.
public class IntegrationTests
{
    public void TestLoginIntegration()
    {
        UserRepository userRepository = new UserRepository();
        AuthService authService = new AuthService(userRepository);

        bool result = authService.Login("user1", "senha123");

        if (result)
            Console.WriteLine("Teste de Integração passou: módulos funcionam juntos.");
        else
            Console.WriteLine("Teste de Integração falhou: problema na integração dos módulos.");
    }
}
