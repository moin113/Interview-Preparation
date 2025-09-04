import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface ResumeData {
  id: number;
  userId: number;
  originalFileName: string;
  skills: string[];
  experience: any[];
  projects: any[];
  uploadedAt: string;
  isProcessed: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class ResumeService {
  private apiUrl = 'http://localhost:7000/api';

  constructor(private http: HttpClient) {}

  uploadResume(file: File): Observable<ResumeData> {
    const formData = new FormData();
    formData.append('file', file);
    
    return this.http.post<ResumeData>(`${this.apiUrl}/resume/upload`, formData);
  }

  getUserResumes(): Observable<ResumeData[]> {
    return this.http.get<ResumeData[]>(`${this.apiUrl}/resume/all`);
  }

  getUserLatestResume(): Observable<ResumeData> {
    return this.http.get<ResumeData>(`${this.apiUrl}/resume`);
  }

  deleteResume(resumeId: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/resume/${resumeId}`);
  }
}
