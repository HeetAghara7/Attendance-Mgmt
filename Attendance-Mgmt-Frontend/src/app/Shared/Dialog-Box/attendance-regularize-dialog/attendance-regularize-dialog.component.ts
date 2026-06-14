import { Component, Inject } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { AttendanceDay, AttendanceStatus, AttendanceStatusEnum, AttendanceType, AttendanceTypeenum } from '../../../Features/Employee-Features/attendance/service/attendanceservice';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { CommonModule } from '@angular/common';

enum AttendanceREgularizeStatus {
  Present = 'Present',
  Absent = 'Absent',
  FirstHalf='FirstHalf',
  SecondHalf='SecondHalf'
}
@Component({
  selector: 'app-attendance-regularize-dialog',
  imports: [CommonModule,ReactiveFormsModule],
  templateUrl: './attendance-regularize-dialog.component.html',
  styleUrl: './attendance-regularize-dialog.component.css',
})
export class AttendanceRegularizeDialogComponent {
  regularizeForm!: FormGroup;

  statusOptions = Object.values(AttendanceREgularizeStatus);

  typeOptions = [
    AttendanceType.WFO,
    AttendanceType.WFH
  ];

  constructor(
    private fb: FormBuilder,
    private dialogRef: MatDialogRef<AttendanceRegularizeDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: AttendanceDay
  ) {}

  ngOnInit(): void {

    this.regularizeForm = this.fb.group({
      requestedStatus: ['', Validators.required],
      requestedType: [''],
      reason: ['', [Validators.required, Validators.minLength(5)]]
    });

    this.regularizeForm.get('requestedStatus')?.valueChanges.subscribe(value => {

      const typeControl = this.regularizeForm.get('requestedType');

      if (value === AttendanceStatus.Absent) {
        typeControl?.setValue(null);
        typeControl?.disable();
      }
      else {
        typeControl?.enable();
      }
    });
  }

  submit(): void {

    if (this.regularizeForm.invalid) {
      this.regularizeForm.markAllAsTouched();
      return;
    }

    const payload = {
      attendanceId: this.data.attendanceId,
      prviousStatus: this.mapStatus(this.data.status),
      requestedStatus: this.mapStatus(
        this.regularizeForm.value.requestedStatus
      ),
      previousType: this.mapType(this.data.attendanceType),
      requestedType: this.regularizeForm.value.requestedType
        ? this.mapType(this.regularizeForm.value.requestedType)
        : null,
      reason: this.regularizeForm.value.reason
    };

    console.log(payload);

    this.dialogRef.close(payload);
  }

  close(): void {
    this.dialogRef.close();
  }

  private mapStatus(status: string): number {

    switch (status) {

      case AttendanceREgularizeStatus.Present:
        return AttendanceStatusEnum.Present;

      case AttendanceREgularizeStatus.Absent:
        return AttendanceStatusEnum.Absent;

      case AttendanceREgularizeStatus.FirstHalf:
        return AttendanceStatusEnum.FirstHalf;

      case AttendanceREgularizeStatus.SecondHalf:
        return AttendanceStatusEnum.SecondHalf;

      default:
        return AttendanceStatusEnum.Absent;
    }
  }

  private mapType(type: string): number {

    switch (type) {

      case AttendanceType.WFO:
        return AttendanceTypeenum.WFO;

      case AttendanceType.WFH:
        return AttendanceTypeenum.WFH;

      default:
        return AttendanceTypeenum.WFO;
    }
  }
}
