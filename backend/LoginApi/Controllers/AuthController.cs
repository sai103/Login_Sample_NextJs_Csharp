using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LoginApi.Models;
using LoginApi.Services;
using System.Security.Claims;

namespace LoginApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserService _userService;
    private readonly JwtService _jwtService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        UserService userService, 
        JwtService jwtService, 
        ILogger<AuthController> logger)
    {
        _userService = userService;
        _jwtService = jwtService;
        _logger = logger;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        try
        {
            _logger.LogInformation("ログイン試行: {Username}", request.Username);

            // ユーザーの検証
            var user = await _userService.ValidateUserAsync(request.Username, request.Password);
            
            if (user == null)
            {
                _logger.LogWarning("ログイン失敗: {Username}", request.Username);
                return Ok(new LoginResponse
                {
                    Success = false,
                    Message = "ユーザー名またはパスワードが間違っています",
                    Token = string.Empty
                });
            }

            // JWTトークンの生成
            var token = _jwtService.GenerateToken(user);
            
            _logger.LogInformation("ログイン成功: {Username}", request.Username);
            
            return Ok(new LoginResponse
            {
                Success = true,
                Message = "ログインに成功しました",
                Token = token,
                User = user
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ログイン処理中にエラーが発生しました");
            return Ok(new LoginResponse
            {
                Success = false,
                Message = "サーバーエラーが発生しました",
                Token = string.Empty
            });
        }
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult> GetCurrentUser()
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            if (userIdClaim == null || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized();
            }

            var user = await _userService.GetUserByIdAsync(userId);
            
            if (user == null)
            {
                return NotFound();
            }

            return Ok(new { 
                success = true, 
                user = new { 
                    id = user.Id, 
                    username = user.Username 
                } 
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ユーザー情報取得中にエラーが発生しました");
            return StatusCode(500, new { success = false, message = "サーバーエラーが発生しました" });
        }
    }

    [HttpPost("logout")]
    [Authorize]
    public ActionResult Logout()
    {
        // JWTトークンの場合、サーバー側でのログアウト処理は特に必要ない
        // クライアント側でトークンを削除すればOK
        return Ok(new { success = true, message = "ログアウトしました" });
    }
}
