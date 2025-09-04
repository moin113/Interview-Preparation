import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface InterviewSession {
  id: number;
  createdAt: string;
  completedAt?: string;
  overallScore?: number;
  status: string;
}

export interface DashboardData {
  totalInterviews: number;
  averageScore: number;
  thisMonthCount: number;
  remainingThisMonth: number;
  recentSessions: InterviewSession[];
}

@Injectable({
  providedIn: 'root'
})
export class DashboardService {
  private apiUrl = 'http://localhost:7000/api';

  constructor(private http: HttpClient) {}

  getDashboardData(): Observable<DashboardData> {
    return this.http.get<DashboardData>(`${this.apiUrl}/reports/dashboard`);
  }

  getInterviewHistory(): Observable<InterviewSession[]> {
    return this.http.get<InterviewSession[]>(`${this.apiUrl}/reports/history`);
  }
}
