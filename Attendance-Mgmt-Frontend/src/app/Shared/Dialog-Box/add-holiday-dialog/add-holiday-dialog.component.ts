import { CommonModule } from '@angular/common';
import { Component, Inject } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  FormGroup,
  FormsModule,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';

import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';

import { MatButtonModule } from '@angular/material/button';
import { RegexPatterns } from '../../../Constant/ConstRegex';

@Component({
  selector: 'app-add-holiday-dialog',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, MatDialogModule, MatButtonModule,FormsModule],
  templateUrl: './add-holiday-dialog.component.html',
  styleUrls: ['./add-holiday-dialog.component.css'],
})
export class AddHolidayDialogComponent {
  holidayForm: FormGroup;

  today = new Date().toISOString().split('T')[0];
  minDate!: string;
  maxDate!: string;
  constructor(private fb: FormBuilder, private dialogRef: MatDialogRef<AddHolidayDialogComponent>,
    @Inject(MAT_DIALOG_DATA)public data: { selectedYear: number }
  ) {
    this.holidayForm = this.fb.group({
      name: [
        '',
        [
          Validators.required,
          Validators.minLength(2),
          Validators.maxLength(20),
          Validators.pattern(RegexPatterns.name),
        ],
      ],
      date: [
        '',
        Validators.required
      ]
    });

    const tomorrow = new Date();
    tomorrow.setDate(tomorrow.getDate() + 1);
    this.minDate = tomorrow.toISOString().split('T')[0];

    this.maxDate =
      `${this.data.selectedYear}-12-31`;
  }

  submit() {
    if (this.holidayForm.invalid) {
      this.holidayForm.markAllAsTouched();

      return;
    }

    this.dialogRef.close(this.holidayForm.value);
  }

  close() {
    this.dialogRef.close();
  }

  get nameControl() {
    return this.holidayForm.get('name');
  }

  get dateControl() {
    return this.holidayForm.get('date');
  }
}
