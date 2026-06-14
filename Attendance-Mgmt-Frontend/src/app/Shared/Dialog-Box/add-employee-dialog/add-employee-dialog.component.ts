import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import {
  FormBuilder,
  FormGroup,
  FormsModule,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { MatDialogRef } from '@angular/material/dialog';
import { RegexPatterns } from '../../../Constant/ConstRegex';

@Component({
  selector: 'app-add-employee-dialog',
  imports: [CommonModule, FormsModule, ReactiveFormsModule],
  templateUrl: './add-employee-dialog.component.html',
  styleUrl: './add-employee-dialog.component.css',
})
export class AddEmployeeDialogComponent {
  employeeForm: FormGroup;
  showPassword = false;
  showConfirmPassword = false;
  constructor(
    private fb: FormBuilder,
    private dialogRef: MatDialogRef<AddEmployeeDialogComponent>
  ) {
    this.employeeForm = this.fb.group(
      {
        name: [
          '',
          [
            Validators.required,
            this.noWhitespaceValidator,
            Validators.minLength(2),
            Validators.maxLength(50),
            Validators.pattern(RegexPatterns.name),
          ],
        ],
        email: [
          '',
          [
            Validators.required,
            this.noWhitespaceValidator,
            Validators.email,
          ],
        ],
        phoneNumber: [
          '',
          [
            Validators.required,
            Validators.pattern(RegexPatterns.phoneNumber),
          ],
        ],
        password: [
          '',
          [
            Validators.required,
            this.noWhitespaceValidator,
            Validators.minLength(6),
            Validators.pattern(RegexPatterns.password),
          ],
        ],
        confirmPassword: [
          '',
          [
            Validators.required,
            this.noWhitespaceValidator,
          ],
        ],
      },
      {
        validators: this.passwordMatchValidator,
      }
    );
  }
  noWhitespaceValidator(control: any) {
    const isWhitespace =
      (control.value || '').trim().length === 0;
  
    return !isWhitespace ? null : { whitespace: true };
  }
  submit() {
    if (this.employeeForm.invalid) {
      this.employeeForm.markAllAsTouched();
      return;
    }
    const formData = {
      ...this.employeeForm.value,
      name: this.employeeForm.value.name.trim(),
      email: this.employeeForm.value.email.trim(),
      password: this.employeeForm.value.password.trim(),
      confirmPassword: this.employeeForm.value.confirmPassword.trim(),
    };
    this.dialogRef.close(formData);
  }
  
  close() {
    this.dialogRef.close();
  }

  get nameControl() {
    return this.employeeForm.get('name');
  }
  get emailControl() {
    return this.employeeForm.get('email');
  }
  get passwordControl() {
    return this.employeeForm.get('password');
  }
  get phoneControl() {
    return this.employeeForm.get('phoneNumber');
  }
  get confirmPasswordControl() {
    return this.employeeForm.get('confirmPassword');
  }
  passwordMatchValidator(form: FormGroup) {
    const password = form.get('password')?.value;

    const confirmPassword = form.get('confirmPassword')?.value;

    if (password !== confirmPassword) {
      return { passwordMismatch: true };
    }

    return null;
  }
}
