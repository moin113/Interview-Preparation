import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Question {
  id: string;
  text: string;
  type: 'HR' | 'Technical';
  difficulty: 'Easy' | 'Medium' | 'Hard';
  category: string;
  expectedAnswer?: string;
  tips?: string[];
  expectedKeywords?: string[];
}

export interface InterviewQuestions {
  hrQuestions: Question[];
  technicalQuestions: Question[];
}

export interface JobDescriptionRequest {
  resumeId: number;
  jobDescription: {
    title: string;
    company: string;
    industry: string;
    level: string;
    description: string;
    keySkills: string[];
  };
}

@Injectable({
  providedIn: 'root'
})
export class QuestionService {
  private apiUrl = 'http://localhost:7000/api';

  constructor(private http: HttpClient) {}

  generateQuestions(resumeId: number): Observable<InterviewQuestions> {
    return this.http.post<InterviewQuestions>(`${this.apiUrl}/questions/generate`, { resumeId });
  }

  generateQuestionsWithJobDescription(request: JobDescriptionRequest): Observable<InterviewQuestions> {
    return this.http.post<InterviewQuestions>(`${this.apiUrl}/questions/generate-with-job`, request);
  }

  getHRQuestions(): Observable<Question[]> {
    return this.http.get<Question[]>(`${this.apiUrl}/questions/hr`);
  }

  getTechnicalQuestions(skills: string[]): Observable<Question[]> {
    return this.http.post<Question[]>(`${this.apiUrl}/questions/technical`, { skills });
  }
}
