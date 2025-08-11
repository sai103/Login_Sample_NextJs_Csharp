using LoginApi.Models;

namespace LoginApi.Services;

public class UserService
{
    // スタブのユーザーデータ（実際のプロジェクトではデータベースから取得）
    private readonly List<User> _users = new()
    {
        new User { Id = 1, Username = "admin", Password = "password" },
        new User { Id = 2, Username = "user", Password = "123456" },
        new User { Id = 3, Username = "test", Password = "test123" }
    };

    public async Task<User?> ValidateUserAsync(string username, string password)
    {
        // 実際のアプリケーションではパスワードはハッシュ化されているべき
        // ここではスタブなので平文で比較
        await Task.Delay(100); // データベースアクセスをシミュレート
        
        return _users.FirstOrDefault(u => 
            u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) && 
            u.Password == password);
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        await Task.Delay(50); // データベースアクセスをシミュレート
        return _users.FirstOrDefault(u => u.Id == id);
    }

    public async Task<User?> GetUserByUsernameAsync(string username)
    {
        await Task.Delay(50); // データベースアクセスをシミュレート
        return _users.FirstOrDefault(u => 
            u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        await Task.Delay(100); // データベースアクセスをシミュレート
        return _users.ToList();
    }
}
