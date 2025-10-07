import { Component } from '@angular/core';
import { EmployeesApi, UploadResponse, PairProjectDetail } from 'src/app/employees.api';

@Component({
  selector: 'app-employee-pairs',
  templateUrl: './employee-pairs.component.html',
  styleUrls: ['./employee-pairs.component.css']
})
export class EmployeePairsComponent {
  loading = false;
  error: string | null = null;

  topPairTitle: string | null = null;
  data: PairProjectDetail[] = [];
  displayedColumns = ['empId1', 'empId2', 'projectId', 'daysWorked'];

  constructor(private api: EmployeesApi) { }

  onFileSelected(evt: Event): void {
    const input = evt.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) return;

    const file = input.files[0];
    this.loading = true;
    this.error = null;
    this.topPairTitle = null;
    this.data = [];

    this.api.uploadCsv(file).subscribe({
      next: (res: UploadResponse) => {
        this.loading = false;

        if (!res.topPair) {
          this.topPairTitle = 'No common projects found.';
          this.data = [];
          return;
        }

        this.topPairTitle = `Top pair: ${res.topPair.empId1}, ${res.topPair.empId2} — Total days: ${res.topPair.totalDaysWorkedTogether}`;
        this.data = res.allCommonProjectsOfTopPair ?? [];
      },
      error: (err: any) => {
        this.loading = false;
        this.error = (err?.error as string) ?? 'Upload failed';
      }
    });
  }
}
