import { HttpClient, HttpEventType } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

export interface PairProjectDetail {
  empId1: number;
  empId2: number;
  projectId: number;
  daysWorked: number;
}
export interface PairSummary {
  empId1: number;
  empId2: number;
  totalDaysWorkedTogether: number;
  projects: PairProjectDetail[];
}
export interface UploadResponse {
  topPair: PairSummary | null;
  allCommonProjectsOfTopPair: PairProjectDetail[];
}

@Injectable({ providedIn: 'root' })
export class EmployeesApi {
  private base = 'https://localhost:7065/api/employees';

  constructor(private http: HttpClient) { }

  uploadCsv(file: File): Observable<UploadResponse> {
    const form = new FormData();
    form.append('file', file, file.name);
    return this.http.post<UploadResponse>(`${this.base}/upload`, form);
  }
}
