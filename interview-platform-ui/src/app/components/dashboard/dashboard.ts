import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { CommonModule } from '@angular/common';
import { AuthService, User } from '../../services/auth.service';
import { DashboardService, DashboardData, InterviewSession } from '../../services/dashboard.service';




@Component({
  selector: 'app-dashboard',
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatProgressBarModule,
    MatDialogModule
  ],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss'
})
export class Dashboard implements OnInit {
  user: User | null = null;
  dashboardData: DashboardData | null = null;
  canStartInterview = true;
  usagePercentage = 0;

  constructor(
    private authService: AuthService,
    private router: Router,
    private dialog: MatDialog,
    private dashboardService: DashboardService
  ) {}

  ngOnInit(): void {
    this.loadUserData();
    this.loadDashboardData();
  }

  private loadUserData(): void {
    this.authService.currentUser$.subscribe(user => {
      this.user = user;
      this.updateInterviewAvailability();
    });
  }

  private loadDashboardData(): void {
    this.dashboardService.getDashboardData().subscribe({
      next: (data) => {
        this.dashboardData = data;
        this.updateInterviewAvailability();
      },
      error: (error) => {
        console.error('Error loading dashboard data:', error);
        // Fallback to empty data
        this.dashboardData = {
          totalInterviews: 0,
          averageScore: 0,
          thisMonthCount: 0,
          remainingThisMonth: 10,
          recentSessions: []
        };
        this.updateInterviewAvailability();
      }
    });
  }

  private updateInterviewAvailability(): void {
    if (this.user?.subscriptionLevel === 1) {
      this.canStartInterview = true;
      this.usagePercentage = 0;
    } else {
      const used = this.dashboardData?.thisMonthCount || 0;
      this.canStartInterview = used < 10;
      this.usagePercentage = (used / 10) * 100;
    }
  }

  startNewInterview(): void {
    if (!this.canStartInterview) {
      this.showUpgradeDialog();
      return;
    }
    // Navigate to resume upload first, then job description, then start interview
    this.router.navigate(['/resume'], {
      queryParams: { flow: 'interview' }
    });
  }

  showUpgradeDialog(): void {
    // For now, directly navigate to upgrade page
    this.router.navigate(['/upgrade']);
  }

  getScoreClass(score?: number): string {
    if (!score) return 'score-unknown';
    if (score >= 8) return 'score-excellent';
    if (score >= 6) return 'score-good';
    if (score >= 4) return 'score-fair';
    return 'score-poor';
  }

  viewReport(sessionId: number): void {
    this.router.navigate(['/report', sessionId]);
  }

  uploadResume(): void {
    this.router.navigate(['/resume']);
  }

  viewHistory(): void {
    this.router.navigate(['/history']);
  }

  generateQuestions(): void {
    this.router.navigate(['/practice-questions']);
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  hasRecentSessions(): boolean {
    return this.dashboardData?.recentSessions != null && this.dashboardData.recentSessions.length > 0;
  }

  getRecentSessions(): InterviewSession[] {
    return this.dashboardData?.recentSessions || [];
  }
}
