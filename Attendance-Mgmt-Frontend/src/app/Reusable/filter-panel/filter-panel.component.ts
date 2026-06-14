import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { FilterField } from '../../Models/Filter-models';
import { CommonModule } from '@angular/common';
import { LeaveFilter } from '../../Features/Manager-Features/leave-request/Service/leave-requestservice';

@Component({
  selector: 'app-filter-panel',
  templateUrl: './filter-panel.component.html',
  styleUrls: ['./filter-panel.component.css'],
  imports: [CommonModule, ReactiveFormsModule, FormsModule],
})
export class FilterPanelComponent implements OnInit {
  @Input() fields: FilterField[] = [];
  @Input() initialValue: Record<string, any> = {};

  @Output() apply = new EventEmitter<any>();
  @Output() activeFiltersChange = new EventEmitter<string[]>();

  activeFilters: string[] = [];

  form!: FormGroup;

  constructor(private fb: FormBuilder) {}

  ngOnInit(): void {
    this.createForm();
  }

  private createForm(): void {
    const controls: Record<string, any> = {};

    this.fields.forEach((field) => {
      controls[field.key] = [this.initialValue?.[field.key] ?? field.defaultValue ?? ''];
    });

    this.form = this.fb.group(controls);
  }

  onApply(): void {
    this.updateActiveFilters();
    this.apply.emit(this.form.value);
  }

  onReset(): void {
    const resetData: any = {};

    this.fields.forEach((field) => {
      resetData[field.key] = field.defaultValue ?? '';
    });

    this.form.patchValue(resetData);
    this.activeFilters = [];
    this.activeFiltersChange.emit([]);
  }

  get activeCount(): number {
    if (!this.form) return 0;

    return Object.values(this.form.value).filter((v) => v !== '' && v !== null && v !== false)
      .length;
  }

  private updateActiveFilters(): void {
    this.activeFilters = [];
    this.fields.forEach((field) => {
      const value = this.form.get(field.key)?.value;
      if (value !== null && value !== '' && value !== false) {
        let displayValue = value;
        if (field.options) {
          const selected = field.options.find((x) => x.value == value);
          displayValue = selected?.label ?? value;
        }
        this.activeFilters.push(`${field.label}: ${displayValue}`);
      }
    });
    this.activeFiltersChange.emit(this.activeFilters);
  }
}
