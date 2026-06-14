import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DashboardService, EmployeeDashboardSummary } from '../service/dashboard-service';

@Component({
  selector: 'app-state-data',
  imports: [CommonModule],
  templateUrl: './state-data.component.html',
  styleUrl: './state-data.component.css',
})
export class StateDataComponent {
  summary: EmployeeDashboardSummary = {} as EmployeeDashboardSummary;

  constructor(
    private dashboardService: DashboardService
  ) { }

  ngOnInit(): void {

    this.loadSummary();
  }

  loadSummary() {

    this.dashboardService
      .getStateData()
      .subscribe({
        next: (res) => {
          if (res.data) {
            this.summary = res.data;
          }
        }
      });
  }
}

