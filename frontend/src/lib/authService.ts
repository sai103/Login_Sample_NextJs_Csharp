// 認証サービス - バックエンドAPIとのやり取りを行う
export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  success: boolean;
  token: string;
  message: string;
  user?: {
    id: number;
    username: string;
  };
}

export interface User {
  id: number;
  username: string;
}

class AuthService {
  private baseUrl = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5000';

  async login(username: string, password: string): Promise<LoginResponse> {
    try {
      const response = await fetch(`${this.baseUrl}/api/auth/login`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ username, password }),
      });

      if (!response.ok) {
        throw new Error('ネットワークエラー');
      }

      const data = await response.json();
      return data;
    } catch (error) {
      console.error('ログインエラー:', error);
      return {
        success: false,
        token: '',
        message: 'ログインに失敗しました',
      };
    }
  }

  async logout(): Promise<void> {
    // ローカルストレージからトークンを削除
    localStorage.removeItem('token');
  }

  async getCurrentUser(): Promise<User | null> {
    const token = localStorage.getItem('token');
    
    if (!token) {
      return null;
    }

    try {
      const response = await fetch(`${this.baseUrl}/api/auth/me`, {
        headers: {
          'Authorization': `Bearer ${token}`,
        },
      });

      if (!response.ok) {
        throw new Error('認証エラー');
      }

      const data = await response.json();
      return data.user;
    } catch (error) {
      console.error('ユーザー情報取得エラー:', error);
      return null;
    }
  }

  isAuthenticated(): boolean {
    return !!localStorage.getItem('token');
  }
}

export const authService = new AuthService();
