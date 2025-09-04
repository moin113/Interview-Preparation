import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, BehaviorSubject } from 'rxjs';
import { tap, catchError } from 'rxjs/operators';

export interface User {
  id: number;
  name: string;
  email: string;
  subscriptionLevel: number;
  mockCount: number;
  createdAt: string;
}

export interface AuthResponse {
  token: string;
  user: User;
  expiresAt: string;
}

export interface RegisterRequest {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  confirmPassword: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'http://localhost:7000/api'; // Update with your API URL
  private currentUserSubject = new BehaviorSubject<User | null>(null);
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor(private http: HttpClient) {
    // Check if user is already logged in and token is valid
    const token = localStorage.getItem('token');
    const user = localStorage.getItem('user');
    if (token && user && !this.isTokenExpired(token)) {
      this.currentUserSubject.next(JSON.parse(user));
    } else if (token && this.isTokenExpired(token)) {
      // Token is expired, clear it
      this.logout();
    }
  }

  register(request: RegisterRequest): Observable<AuthResponse> {
    console.log('Sending registration request to:', `${this.apiUrl}/auth/register`);
    console.log('Request data:', request);
    return this.http.post<AuthResponse>(`${this.apiUrl}/auth/register`, request)
      .pipe(
        tap(response => {
          console.log('Registration response:', response);
          this.handleAuthResponse(response);
        }),
        catchError(error => {
          console.error('Registration error details:', error);
          console.error('Error status:', error.status);
          console.error('Error message:', error.message);
          console.error('Error body:', error.error);
          throw error;
        })
      );
  }

  login(request: LoginRequest): Observable<AuthResponse> {
    console.log('Sending login request to:', `${this.apiUrl}/auth/login`);
    console.log('Request data:', { email: request.email, password: '[HIDDEN]' });

    return this.http.post<AuthResponse>(`${this.apiUrl}/auth/login`, request)
      .pipe(
        tap(response => {
          console.log('Login response:', response);
          this.handleAuthResponse(response);
        }),
        catchError(error => {
          console.error('Login error details:', error);
          console.error('Error status:', error.status);
          console.error('Error message:', error.message);
          console.error('Error body:', error.error);

          // Enhance error handling
          if (error.status === 0) {
            error.error = { message: 'Unable to connect to server. Please check your internet connection and ensure the server is running.' };
          } else if (error.status === 401) {
            error.error = { message: error.error?.message || 'Invalid email or password. Please check your credentials and try again.' };
          } else if (error.status === 500) {
            error.error = { message: 'Server error. Please try again later.' };
          } else if (!error.error?.message) {
            error.error = { message: 'Login failed. Please try again.' };
          }

          throw error;
        })
      );
  }

  logout(): void {
    // Clear all stored data
    localStorage.removeItem('token');
    localStorage.removeItem('user');

    // Clear session storage as well
    sessionStorage.clear();

    // Reset current user
    this.currentUserSubject.next(null);

    console.log('User logged out successfully');
  }

  isLoggedIn(): boolean {
    const token = localStorage.getItem('token');
    if (!token) {
      return false;
    }

    // Check if token is expired
    if (this.isTokenExpired(token)) {
      this.logout();
      return false;
    }

    return true;
  }

  getToken(): string | null {
    return localStorage.getItem('token');
  }

  getCurrentUser(): User | null {
    return this.currentUserSubject.value;
  }

  private handleAuthResponse(response: AuthResponse): void {
    localStorage.setItem('token', response.token);
    localStorage.setItem('user', JSON.stringify(response.user));
    this.currentUserSubject.next(response.user);
  }

  private isTokenExpired(token: string): boolean {
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      const currentTime = Math.floor(Date.now() / 1000);
      return payload.exp < currentTime;
    } catch (error) {
      // If we can't parse the token, consider it expired
      return true;
    }
  }
}
