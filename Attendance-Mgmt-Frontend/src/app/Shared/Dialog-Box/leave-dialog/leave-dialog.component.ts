import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { MatDialogRef } from '@angular/material/dialog';
import { LEAVE_TYPE_OPTIONS } from '../../../Constant/OtherConst';

@Component({
  selector: 'app-leave-dialog',
  imports: [ReactiveFormsModule,FormsModule,CommonModule],
  templateUrl: './leave-dialog.component.html',
  styleUrl: './leave-dialog.component.css',
})
export class LeaveDialogComponent {
  leaveForm: FormGroup;

  leaveTypes = LEAVE_TYPE_OPTIONS;

  constructor(
    private fb: FormBuilder,
    private dialogRef: MatDialogRef<LeaveDialogComponent>
  ) {
    this.leaveForm = this.fb.group(
      {
        reason: [
          '',
          [
            Validators.required,
            this.noWhitespaceValidator,
            Validators.minLength(5),
            Validators.maxLength(250),
          ],
        ],

        startDate: ['', Validators.required],

        endDate: ['', Validators.required],

        leaveType: ['', Validators.required],
      },
      {
        validators: this.dateValidator,
      }
    );
  }

  submit() {
    if (this.leaveForm.invalid) {
      this.leaveForm.markAllAsTouched();
      return;
    }

    const formData = {
      ...this.leaveForm.value,
      reason: this.leaveForm.value.reason.trim(),
    };

    this.dialogRef.close(formData);
  }

  close() {
    this.dialogRef.close();
  }

  noWhitespaceValidator(
    control: AbstractControl
  ): ValidationErrors | null {
    const value = (control.value || '').trim();

    return value.length === 0
      ? { whitespace: true }
      : null;
  }

  dateValidator(
    form: AbstractControl
  ): ValidationErrors | null {
    const startDate = form.get('startDate')?.value;
    const endDate = form.get('endDate')?.value;

    if (!startDate || !endDate) {
      return null;
    }

    const today = new Date();
    today.setHours(0, 0, 0, 0);

    const start = new Date(startDate);
    const end = new Date(endDate);

    if (start < today) {
      return { pastStartDate: true };
    }

    if (start > end) {
      return { invalidDateRange: true };
    }

    return null;
  }

  get reasonControl() {
    return this.leaveForm.get('reason');
  }

  get startDateControl() {
    return this.leaveForm.get('startDate');
  }

  get endDateControl() {
    return this.leaveForm.get('endDate');
  }

  get leaveTypeControl() {
    return this.leaveForm.get('leaveType');
  }

  get todayDate(): string {
    return new Date().toISOString().split('T')[0];
  }
}
