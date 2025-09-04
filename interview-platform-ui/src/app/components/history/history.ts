import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatChipsModule } from '@angular/material/chips';
import { CommonModule } from '@angular/common';
import { DashboardService, InterviewSession } from '../../services/dashboard.service';
import { Footer } from '../footer/footer';

@Component({
  selector: 'app-history',
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatProgressBarModule,
    MatChipsModule,
    Footer
  ],
  templateUrl: './history.html',
  styleUrl: './history.scss'
})
export class History implements OnInit {
  interviewSessions: InterviewSession[] = [];
  isLoading = false;

  constructor(
    private dashboardService: DashboardService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadInterviewHistory();
  }

  private loadInterviewHistory(): void {
    this.isLoading = true;
    this.dashboardService.getInterviewHistory().subscribe({
      next: (sessions) => {
        this.interviewSessions = sessions;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading interview history:', error);
        this.isLoading = false;
      }
    });
  }

  getScoreClass(score?: number): string {
    if (!score) return 'score-unknown';
    if (score >= 8) return 'score-excellent';
    if (score >= 6) return 'score-good';
    if (score >= 4) return 'score-fair';
    return 'score-poor';
  }

  getStatusClass(status: string): string {
    switch (status.toLowerCase()) {
      case 'completed': return 'status-completed';
      case 'inprogress': return 'status-in-progress';
      case 'cancelled': return 'status-cancelled';
      default: return 'status-unknown';
    }
  }

  viewReport(sessionId: number): void {
    // Navigate to report view (to be implemented)
    this.router.navigate(['/report', sessionId]);
  }

  retakeInterview(session: InterviewSession): void {
    // Navigate to resume selection for new interview
    this.router.navigate(['/resume'], {
      queryParams: { flow: 'interview' }
    });
  }

  startNewInterview(): void {
    // Navigate to resume selection for new interview
    this.router.navigate(['/resume'], {
      queryParams: { flow: 'interview' }
    });
  }

  goBack(): void {
    this.router.navigate(['/dashboard']);
  }

  hasInterviews(): boolean {
    return this.interviewSessions.length > 0;
  }

  getCompletedInterviews(): InterviewSession[] {
    return this.interviewSessions.filter(s => s.status.toLowerCase() === 'completed');
  }

  getInProgressInterviews(): InterviewSession[] {
    return this.interviewSessions.filter(s => s.status.toLowerCase() === 'inprogress');
  }

  getAverageScore(): number {
    const completedSessions = this.getCompletedInterviews();
    if (completedSessions.length === 0) return 0;
    
    const totalScore = completedSessions.reduce((sum, session) => sum + (session.overallScore || 0), 0);
    return totalScore / completedSessions.length;
  }
}
