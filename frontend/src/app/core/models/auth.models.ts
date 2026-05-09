export interface AuthRequest {
  userId: string;
  password: string;
  deviceName?: string;
}

export interface RegisterRequest extends AuthRequest {
  displayName: string;
}

export interface ForgotPasswordRequest {
  userId: string;
  displayName: string;
  newPassword: string;
}

export interface AuthResponse {
  id: string;
  userId: string;
  displayName: string;
  role: 'Admin' | 'Student' | string;
  token: string;
  expiresAt: string;
  refreshToken: string;
  refreshTokenExpiresAt: string;
}

export interface ApiResponse<T> {
  data: T;
  message: string;
}
