import { CommonModule } from '@angular/common';
import { Component, Inject } from '@angular/core';
import {
  FormBuilder,
  FormGroup,
  FormsModule,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import {
  MAT_DIALOG_DATA,
  MatDialogRef
} from '@angular/material/dialog';
import { RegexPatterns } from '../../../Constant/ConstRegex';

@Component({
  selector: 'app-leave-action-dialog',
  imports: [CommonModule, FormsModule, ReactiveFormsModule],
  templateUrl: './leave-action-dialog.component.html',
  styleUrls: ['./leave-action-dialog.component.css']
})
export class LeaveActionDialogComponent {

  leaveActionForm!: FormGroup;

  constructor(
    private fb: FormBuilder,
    private dialogRef: MatDialogRef<LeaveActionDialogComponent>,

    @Inject(MAT_DIALOG_DATA)
    public data: {
      id: number;
      action: 'approve' | 'reject';
    }
  ) {

    this.leaveActionForm = this.fb.group({
      managerComment: [
        '',
        [
          Validators.maxLength(250),
          Validators.pattern(RegexPatterns.noOnlySpaces)
        ]
      ]
    });

  }

  get managerCommentControl() {
    return this.leaveActionForm.get('managerComment');
  }

  submit(): void {
    if (this.leaveActionForm.invalid) {
      this.leaveActionForm.markAllAsTouched();
      return;
    }

    this.dialogRef.close({
      id: this.data.id,
      action: this.data.action,
      managerComment:
        this.leaveActionForm.value.managerComment?.trim()
    });
  }

  close(): void {
    this.dialogRef.close();
  }
}