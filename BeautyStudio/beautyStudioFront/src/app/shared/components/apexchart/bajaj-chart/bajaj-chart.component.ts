import { Component, ViewChild } from '@angular/core';

import { NgApexchartsModule, ChartComponent, ApexOptions } from 'ng-apexcharts';

@Component({
  selector: 'app-bajaj-chart',
  imports: [NgApexchartsModule],
  templateUrl: './bajaj-chart.component.html',
  styleUrl: './bajaj-chart.component.scss',
})
export class BajajChartComponent {
  @ViewChild('chart') chart!: ChartComponent;
  chartOptions: ApexOptions;

  constructor() {
    this.chartOptions = {
      chart: {
        type: 'area',
        height: 95,
        stacked: true,
        sparkline: {
          enabled: true,
        },
        background: 'transparent',
      },
      stroke: {
        curve: 'smooth',
        width: 1,
      },
      series: [
        {
          data: [0, 15, 10, 50, 30, 40, 25],
        },
      ],
      tooltip: {
        theme: 'light',
        fixed: {
          enabled: false,
        },
        x: {
          show: false,
        },
        y: {
          title: {
            formatter: () => 'Ticket ',
          },
        },
        marker: {
          show: false,
        },
      },
      colors: ['#673ab7'],
    };
  }
}
