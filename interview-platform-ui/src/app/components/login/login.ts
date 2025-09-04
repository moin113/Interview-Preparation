import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatTabsModule } from '@angular/material/tabs';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../services/auth.service';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-login',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatTabsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule
  ],
  templateUrl: './login.html',
  styleUrl: './login.scss'
})
export class Login implements OnInit, OnDestroy {
  loginForm!: FormGroup;
  registerForm!: FormGroup;
  hidePassword = true;
  hideRegisterPassword = true;
  hideConfirmPassword = true;
  isLoading = false;
  errorMessage = '';
  successMessage = '';
  private subscriptions = new Subscription();

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    this.initializeForms();
    this.clearMessages();
    this.checkForLogoutMessage();
  }

  ngOnDestroy(): void {
    this.subscriptions.unsubscribe();
  }

  passwordMatchValidator(form: FormGroup) {
    const password = form.get('password');
    const confirmPassword = form.get('confirmPassword');

    if (password && confirmPassword && password.value !== confirmPassword.value) {
      confirmPassword.setErrors({ passwordMismatch: true });
      return { passwordMismatch: true };
    }

    if (confirmPassword?.hasError('passwordMismatch')) {
      delete confirmPassword.errors?.['passwordMismatch'];
      if (Object.keys(confirmPassword.errors || {}).length === 0) {
        confirmPassword.setErrors(null);
      }
    }

    return null;
  }

  private initializeForms(): void {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(1)]]
    });

    this.registerForm = this.fb.group({
      firstName: ['', [Validators.required, Validators.minLength(1)]],
      lastName: ['', [Validators.required, Validators.minLength(1)]],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [
        Validators.required,
        Validators.minLength(8),
        Validators.pattern(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[!@#$%^&*()_+\-=\[\]{};':"\\|,.<>\/?])[A-Za-z\d!@#$%^&*()_+\-=\[\]{};':"\\|,.<>\/?]{8,}$/)
      ]],
      confirmPassword: ['', [Validators.required, Validators.minLength(1)]]
    }, { validators: this.passwordMatchValidator });
  }

  onLogin(): void {
    this.clearMessages();

    // Mark all fields as touched to show validation errors
    this.loginForm.markAllAsTouched();

    if (this.loginForm.valid && !this.isLoading) {
      this.isLoading = true;

      this.authService.login(this.loginForm.value).subscribe({
        next: (response) => {
          this.isLoading = false;
          this.successMessage = 'Login successful! Redirecting...';
          setTimeout(() => this.router.navigate(['/dashboard']), 1500);
        },
        error: (error) => {
          this.isLoading = false;
          console.error('Login component error:', error);

          // Handle specific error cases
          if (error.status === 0) {
            this.errorMessage = 'Unable to connect to server. Please check your internet connection and ensure the server is running.';
          } else if (error.status === 401) {
            this.errorMessage = error.error?.message || 'Invalid email or password. Please check your credentials and try again.';
          } else if (error.status === 500) {
            this.errorMessage = 'Server error. Please try again later.';
          } else {
            this.errorMessage = error.error?.message || 'Login failed. Please try again.';
          }
        }
      });
    } else if (!this.loginForm.valid) {
      // Provide specific validation error messages
      const errors = [];
      if (this.loginForm.get('email')?.hasError('required')) {
        errors.push('Email is required');
      } else if (this.loginForm.get('email')?.hasError('email')) {
        errors.push('Please enter a valid email address');
      }
      if (this.loginForm.get('password')?.hasError('required')) {
        errors.push('Password is required');
      }

      this.errorMessage = errors.length > 0 ? errors.join('. ') : 'Please fill in all required fields correctly.';
    }
  }

  onRegister(): void {
    this.clearMessages();

    // Mark all fields as touched to show validation errors
    this.registerForm.markAllAsTouched();

    if (this.registerForm.valid && !this.isLoading) {
      this.isLoading = true;

      this.authService.register(this.registerForm.value).subscribe({
        next: (response) => {
          this.isLoading = false;
          this.successMessage = 'Account created successfully! Redirecting...';
          setTimeout(() => this.router.navigate(['/dashboard']), 1500);
        },
        error: (error) => {
          this.isLoading = false;
          console.error('Registration error:', error);

          // Handle specific error messages
          if (error.status === 400) {
            this.errorMessage = error.error?.message || 'Registration failed. Please check your information.';
          } else if (error.status === 500) {
            this.errorMessage = 'Server error. Please try again later.';
          } else if (error.status === 0) {
            this.errorMessage = 'Unable to connect to server. Please check your internet connection.';
          } else {
            this.errorMessage = error.error?.message || 'Registration failed. Please try again.';
          }
        }
      });
    } else if (!this.registerForm.valid) {
      // Provide specific validation error messages
      const errors = [];
      if (this.registerForm.get('firstName')?.hasError('required')) {
        errors.push('First name is required');
      }
      if (this.registerForm.get('lastName')?.hasError('required')) {
        errors.push('Last name is required');
      }
      if (this.registerForm.get('email')?.hasError('required')) {
        errors.push('Email is required');
      } else if (this.registerForm.get('email')?.hasError('email')) {
        errors.push('Please enter a valid email address');
      }
      if (this.registerForm.get('password')?.hasError('required')) {
        errors.push('Password is required');
      } else if (this.registerForm.get('password')?.hasError('minlength')) {
        errors.push('Password must be at least 8 characters');
      } else if (this.registerForm.get('password')?.hasError('pattern')) {
        errors.push('Password must contain uppercase, lowercase, number and special character');
      }
      if (this.registerForm.get('confirmPassword')?.hasError('required')) {
        errors.push('Please confirm your password');
      } else if (this.registerForm.get('confirmPassword')?.hasError('passwordMismatch')) {
        errors.push('Passwords do not match');
      }

      this.errorMessage = errors.length > 0 ? errors.join('. ') : 'Please fill in all required fields correctly.';
    }
  }

  private clearMessages(): void {
    this.errorMessage = '';
    this.successMessage = '';
  }

  isPasswordValid(): boolean {
    const password = this.registerForm.get('password')?.value || '';
    const pattern = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[!@#$%^&*()_+\-=\[\]{};':"\\|,.<>\/?])[A-Za-z\d!@#$%^&*()_+\-=\[\]{};':"\\|,.<>\/?]{8,}$/;
    return pattern.test(password);
  }

  getPasswordValidationMessage(): string {
    const password = this.registerForm.get('password')?.value || '';
    const errors = [];

    if (password.length < 8) {
      errors.push('at least 8 characters');
    }
    if (!/(?=.*[a-z])/.test(password)) {
      errors.push('lowercase letter');
    }
    if (!/(?=.*[A-Z])/.test(password)) {
      errors.push('uppercase letter');
    }
    if (!/(?=.*\d)/.test(password)) {
      errors.push('number');
    }
    if (!/(?=.*[!@#$%^&*()_+\-=\[\]{};':"\\|,.<>\/?])/.test(password)) {
      errors.push('special character');
    }

    return errors.length > 0 ? `Password needs: ${errors.join(', ')}` : '';
  }

  private checkForLogoutMessage(): void {
    const reason = this.route.snapshot.queryParams['reason'];
    if (reason === 'expired') {
      this.errorMessage = 'Your session has expired. Please log in again.';
    } else if (reason === 'session-expired') {
      this.errorMessage = 'Your session has expired. Please log in again.';
    }
  }

  private resetForms(): void {
    this.loginForm.reset();
    this.registerForm.reset();
    this.clearMessages();
    this.isLoading = false;
  }
}
