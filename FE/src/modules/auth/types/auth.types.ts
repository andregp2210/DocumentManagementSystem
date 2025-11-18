export type Role = "Admin" | "Manager" | "Contributor" | "View";

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  user: UserDto;
  expiresAt: string;
}

export interface UserDto {
  id: string;
  email: string;
  name: string;
  role: string;
}
