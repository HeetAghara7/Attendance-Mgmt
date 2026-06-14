import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { LoginRequest, Loginservice, UserRole } from '../Service/loginservice';
import { AuthCookieService } from '../../../Core/Service/AuthCookieService';
import { Router } from '@angular/router';
import { APP_ROUTES } from '../../../Constant/ConstAppRoutes';
import { Toasterservice } from '../../../Core/Service/toaster-service';
import { SignalrService } from '../../../Core/Service/signalr-service';
@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule ,CommonModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css',
})
export class LoginComponent {
  loginForm: FormGroup<{
    email: FormControl<string>;
    password: FormControl<string>;
  }>;
  showPassword = false;

  constructor(private fb: FormBuilder , private loginservice : Loginservice , 
              private cookieservice : AuthCookieService ,  private signalrService: SignalrService, 
              private router : Router,private toasterService:Toasterservice) {

    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]]
    }) as FormGroup<{
      email: FormControl<string>;
      password: FormControl<string>;
    }>;
  }

  get email() {
    return this.loginForm.get('email');
  }

  get password() {
    return this.loginForm.get('password');
  }

  togglePassword() {
    this.showPassword = !this.showPassword;
  }
  
  onSubmit() {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }
    this.loginservice.login(this.loginForm.value as LoginRequest)
      .subscribe({
        next: (res) => {
          this.cookieservice.setToken(res.data!.accessToken!);
          const role = this.cookieservice.getUserRole();
          if (role === UserRole.Manager) {
            this.router.navigate([APP_ROUTES.MANAGER_DASHBOARD]);
            this.signalrService.startConnection();
          }
          else if (role === UserRole.Employee) {
            this.router.navigate([APP_ROUTES.EMPLOYEE_DASHBOARD]);
            this.signalrService.startConnection();
          }
        },
        error: (err) => {
          this.toasterService.error(err.error.message)
        }
      });
  }
}