import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { ChartData, ChartOptions, ChartType } from 'chart.js';
import {
  ManagerDashboardservice,
  WeeklyAttendanceChartDto,
} from '../Service/manager-dashboardservice';
import { BaseChartDirective } from 'ng2-charts';
import { Toasterservice } from '../../../../Core/Service/toaster-service';

@Component({
  selector: 'app-attendance-chart',
  imports: [BaseChartDirective],
  templateUrl: './attendance-chart.component.html',
  styleUrls: ['./attendance-chart.component.css'],
})
export class AttendanceChartComponent implements OnInit {

  barChartType: 'bar' = 'bar';
  barChartData: ChartData<'bar'> = { labels: [], datasets: [] };
  barChartOptions: ChartOptions<'bar'> = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: { legend: { display: false } },
    scales: {
      x: { grid: { display: false } },
      y: { beginAtZero: true, ticks: { stepSize: 1, precision: 0 }, grid: { color: '#f5f5f5' } },
    },
  };

  private mockData = [
    { day: 'Monday',    presentCount: 8, absentCount: 2, halfDayCount: 1 },
    { day: 'Tuesday',   presentCount: 9, absentCount: 1, halfDayCount: 2 },
    { day: 'Wednesday', presentCount: 7, absentCount: 3, halfDayCount: 1 },
    { day: 'Thursday',  presentCount: 10, absentCount: 0, halfDayCount: 2 },
    { day: 'Friday',    presentCount: 6, absentCount: 4, halfDayCount: 1 },
    { day: 'Saturday',  presentCount: 4, absentCount: 1, halfDayCount: 0 },
    { day: 'Sunday',    presentCount: 2, absentCount: 0, halfDayCount: 0 },
  ];

  constructor(private dashboardService: ManagerDashboardservice ,private toasterService : Toasterservice) {}

  ngOnInit(): void {
    this.loadWeeklyAttendanceChart();
  }
  loadWeeklyAttendanceChart() {
    this.dashboardService.getWeeklyAttendance().subscribe({
      next: (res) => {
        if (!res.data) return;
        const data = res.data;
        this.barChartData = {
          labels: data.map((d) => d.day),
          datasets: [
            {
              label: 'Present',
              data: data.map((d) => d.presentCount),
              backgroundColor: '#4CAF50',
              borderRadius: 6,
              barPercentage: 0.4,
              categoryPercentage : 0.5
            },
            {
              label: 'Absent',
              data: data.map((d) => d.absentCount),
              backgroundColor: '#F44336',
              borderRadius: 6,
              barPercentage: 0.4,
              categoryPercentage : 0.5
            },
            {
              label: 'Half Day',
              data: data.map((d) => d.halfDayCount),
              backgroundColor: '#FF9800',
              borderRadius: 6,
              barPercentage: 0.4,
              categoryPercentage : 0.5
            },
          ],
        };
      },
      error: (err) => {
        this.toasterService.error(err.error.message);
      },
    });
  }

}
