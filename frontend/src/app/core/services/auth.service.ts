import { HttpClient } from '@angular/common/http';
import { Injectable, computed, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ApiResponse,
  AuthRequest,
  AuthResponse,
  ForgotPasswordRequest,
  RegisterRequest
} from '../models/auth.models';

const storageKey = 'aspirant.auth';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly session = signal<AuthResponse | null>(this.readSession());
  readonly user = computed(() => this.session());
  readonly isAuthenticated = computed(() => Boolean(this.session()?.token));

  constructor(
    private readonly http: HttpClient,
    private readonly router: Router
  ) {}

  login(payload: AuthRequest): Observable<ApiResponse<AuthResponse>> {
    return this.http
      .post<ApiResponse<AuthResponse>>(`${environment.apiUrl}/auth/login`, {
        ...payload,
        deviceName: navigator.userAgent.slice(0, 120)
      })
      .pipe(tap((response) => this.persist(response.data)));
  }

  register(payload: RegisterRequest): Observable<ApiResponse<AuthResponse>> {
    return this.http
      .post<ApiResponse<AuthResponse>>(`${environment.apiUrl}/auth/register`, payload)
      .pipe(tap((response) => this.persist(response.data)));
  }

  forgotPassword(payload: ForgotPasswordRequest): Observable<ApiResponse<object>> {
    return this.http.post<ApiResponse<object>>(`${environment.apiUrl}/auth/forgot-password`, payload);
  }

  token(): string | null {
    return this.session()?.token ?? null;
  }

  refreshToken(): string | null {
    return this.session()?.refreshToken ?? null;
  }

  refresh(): Observable<ApiResponse<AuthResponse>> {
    return this.http
      .post<ApiResponse<AuthResponse>>(`${environment.apiUrl}/auth/refresh`, {
        refreshToken: this.refreshToken(),
        deviceName: navigator.userAgent.slice(0, 120)
      })
      .pipe(tap((response) => this.persist(response.data)));
  }

  hasRole(role: string): boolean {
    return this.session()?.role === role;
  }

  logout(): void {
    const refreshToken = this.refreshToken();
    if (refreshToken) {
      this.http.post(`${environment.apiUrl}/auth/logout`, { refreshToken }).subscribe();
    }
    localStorage.removeItem(storageKey);
    this.session.set(null);
    this.router.navigateByUrl('/');
  }

  private persist(auth: AuthResponse): void {
    localStorage.setItem(storageKey, JSON.stringify(auth));
    this.session.set(auth);
  }

  private readSession(): AuthResponse | null {
    const raw = localStorage.getItem(storageKey);
    if (!raw) {
      return null;
    }

    try {
      const parsed = JSON.parse(raw) as AuthResponse;
      return new Date(parsed.expiresAt).getTime() > Date.now() ? parsed : null;
    } catch {
      localStorage.removeItem(storageKey);
      return null;
    }
  }
}
