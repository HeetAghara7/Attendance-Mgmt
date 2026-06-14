import { Component, OnInit } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

import { BaseChartDirective } from 'ng2-charts';

import {
  ChartData,
  ChartOptions,
  ChartType
} from 'chart.js';

import {
  AttendancePieChart,
  DashboardService
} from '../service/dashboard-service';

@Component({
  selector: 'app-piechart',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    CommonModule,
    BaseChartDirective
  ],
  templateUrl: './piechart.component.html',
  styleUrls: ['./piechart.component.css'],
})
export class PiechartComponent implements OnInit {

  chartData!: AttendancePieChart;

  pieChartType: 'doughnut' = 'doughnut';
  pieChartData: ChartData<'doughnut', number[], string> = {
    labels: [],
    datasets: [],
  };

  pieChartOptions: ChartOptions<'doughnut'> = {
    responsive: true,
    maintainAspectRatio: false,
  
    plugins: {
      legend: {
        display: false
      }
    },
  
    cutout: '78%'
  };

  constructor(
    private dashboardService: DashboardService
  ) {}

  ngOnInit(): void {

    this.loadChart();
  }

  loadChart() {

    this.dashboardService
      .getPieData()
      .subscribe({
        next: (res) => {

          if (res.data) {

            this.chartData = res.data;

            this.pieChartData = {
              labels: [
                'Present',
                'Absent',
                'First Half',
                'Second Half'
              ],

              datasets: [
                {
                  data: [
                    this.chartData.present,
                    this.chartData.absent,
                    this.chartData.firstHalf,
                    this.chartData.secondHalf,
                  ],

                  backgroundColor: [
                    '#4CAF50',
                    '#F44336',
                    '#FF9800',
                    '#2196F3'
                  ],

                  borderWidth: 0,
                  hoverOffset: 6
                },
              ],
            };
          }
        },
      });
  }

  get totalAttendance(): number {

    if (!this.chartData) {
      return 0;
    }

    return (
      this.chartData.present +
      this.chartData.absent +
      this.chartData.firstHalf +
      this.chartData.secondHalf
    );
  }
}