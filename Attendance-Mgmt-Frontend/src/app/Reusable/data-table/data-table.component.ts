import { Component, Input, Output, EventEmitter, HostListener } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SortingDirection } from '../../Constant/OtherConst';
import { FormsModule } from '@angular/forms';
import { LeaveStatus } from '../../Models/Filter-models';

export interface TableColumn {
  key: string;
  label: string;
  sortable?: boolean;
}

@Component({
  selector: 'app-data-table',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './data-table.component.html',
  styleUrl: './data-table.component.css',
})
export class DataTableComponent {
  @Input() columns: TableColumn[] = [];
  @Input() data: any[] = [];
  @Input() totalRecords = 0;

  @Input() pageSize = 10;
  @Input() pageIndex = 0;

  @Input() loading = false;
  @Input() showPagination = true;
  @Input() showActions = false;
  @Input() actions: string[] = [];
  @Input() rowClickable = false;

  @Output() pageChange = new EventEmitter<{ pageIndex: number; pageSize: number }>();
  @Output() sortChange = new EventEmitter<{ sortBy: string; sortDir: SortingDirection }>();
  @Output() actionClick = new EventEmitter<{ action: string; row: number }>();
  @Output() rowClick = new EventEmitter<number>();

  currentSortBy = '';
  currentSortDir: SortingDirection = SortingDirection.ASC;
  sortingDirection = SortingDirection;
  Math = Math;
  openMenuId: number | null = null;

  onSort(col: TableColumn) {
    if (!col.sortable) return;

    if (this.currentSortBy === col.key) {
      this.currentSortDir =
        this.currentSortDir === SortingDirection.ASC ? SortingDirection.DESC : SortingDirection.ASC;
    } else {
      this.currentSortBy = col.key;
      this.currentSortDir = SortingDirection.ASC;
    }

    this.pageIndex = 0;

    this.sortChange.emit({
      sortBy: this.currentSortBy,
      sortDir: this.currentSortDir,
    });
  }
  prev() {
    if (this.pageIndex > 0) {
      this.pageIndex--;
      this.emitPage();
    }
  }

  next() {
    if ((this.pageIndex + 1) * this.pageSize < this.totalRecords) {
      this.pageIndex++;
      this.emitPage();
    }
  }

  changeSize(event: Event) {
    const value = (event.target as HTMLSelectElement).value;

    this.pageSize = Number(value);
    this.pageIndex = 0;

    this.emitPage();
  }

  emitPage() {
    this.pageChange.emit({
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
    });
  }
  getStatusClass(status: string): string {
    switch (status) {
      case LeaveStatus.Approved:
        return 'badge-approved';

      case LeaveStatus.Pending:
        return 'badge-pending';

      case LeaveStatus.Rejected:
        return 'badge-rejected';

      case LeaveStatus.Cancelled:
        return 'badge-cancelled'
        
      default:
        return '';
    }
  }
  toggleMenu(id: number): void {
    this.openMenuId = this.openMenuId === id ? null : id;
  }
  onAction(action: string, row: number): void {
    this.actionClick.emit({
      action,
      row,
    });
    this.openMenuId = null;
  }
  @HostListener('document:click', ['$event'])
  onClickOutside(event: MouseEvent): void {
    const target = event.target as HTMLElement;

    if (!target.closest('.action-menu')) {
      this.openMenuId = null;
    }
  }
  onRowClick(row: number): void {
    if (!this.rowClickable) {
      return;
    }
    this.rowClick.emit(row);
  }
}
