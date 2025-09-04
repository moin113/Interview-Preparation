import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatChipsModule } from '@angular/material/chips';
import { Subscription } from 'rxjs';

import { SignalRService, QuestionData, InterviewCompletedData } from '../../services/signalr.service';
import { ResumeService } from '../../services/resume.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-interview',
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatProgressBarModule,
    MatFormFieldModule,
    MatInputModule,
    MatSnackBarModule,
    MatDialogModule,
    MatChipsModule
  ],
  templateUrl: './interview.html',
  styleUrl: './interview.scss'
})
export class Interview implements OnInit, OnDestroy {
  currentQuestion: QuestionData | null = null;
  userAnswer: string = '';
  isLoading = false;
  isConnecting = false;
  connectionState = 'Disconnected';
  userResumes: any[] = [];
  selectedResumeId: number | null = null;
  interviewStarted = false;
  isSubmittingAnswer = false;

  private subscriptions: Subscription[] = [];

  constructor(
    private signalRService: SignalRService,
    private resumeService: ResumeService,
    private authService: AuthService,
    private router: Router,
    private snackBar: MatSnackBar,
    private dialog: MatDialog
  ) {}

  ngOnInit(): void {
    this.loadUserResumes();
    this.setupSignalRSubscriptions();
  }

  ngOnDestroy(): void {
    this.subscriptions.forEach(sub => sub.unsubscribe());
    this.signalRService.stopConnection();
  }

  private loadUserResumes(): void {
    this.resumeService.getUserResumes().subscribe({
      next: (resumes) => {
        this.userResumes = resumes;
        if (resumes.length > 0) {
          this.selectedResumeId = resumes[0].id; // Select the first resume by default
        }
      },
      error: (error) => {
        console.error('Error loading resumes:', error);
        this.snackBar.open('Failed to load resumes. Please try again.', 'Close', {
          duration: 3000,
          panelClass: ['error-snackbar']
        });
      }
    });
  }

  private setupSignalRSubscriptions(): void {
    // Connection state subscription
    const connectionSub = this.signalRService.connectionState$.subscribe(state => {
      this.connectionState = state;
      this.isConnecting = state === 'Connecting' || state === 'Reconnecting';
    });

    // Current question subscription
    const questionSub = this.signalRService.currentQuestion$.subscribe(questionData => {
      if (questionData) {
        console.log('Received new question:', questionData);

        // If we were submitting an answer, show success feedback
        if (this.isSubmittingAnswer) {
          this.snackBar.open('Answer submitted successfully!', '', {
            duration: 2000,
            panelClass: ['success-snackbar']
          });
        }

        this.currentQuestion = questionData;
        this.userAnswer = ''; // Clear previous answer
        this.isSubmittingAnswer = false; // Reset submission state
        this.isLoading = false; // Reset loading state
      }
    });

    // Interview error subscription
    const errorSub = this.signalRService.interviewError$.subscribe(error => {
      if (error) {
        this.isLoading = false;
        this.isSubmittingAnswer = false;
        this.snackBar.open(error, 'Close', {
          duration: 5000,
          panelClass: ['error-snackbar']
        });
      }
    });

    // Interview completed subscription
    const completedSub = this.signalRService.interviewCompleted$.subscribe(data => {
      if (data) {
        this.handleInterviewCompleted(data);
      }
    });

    this.subscriptions.push(connectionSub, questionSub, errorSub, completedSub);
  }

  async startInterview(): Promise<void> {
    if (!this.selectedResumeId) {
      this.snackBar.open('Please select a resume first.', 'Close', {
        duration: 3000,
        panelClass: ['error-snackbar']
      });
      return;
    }

    this.isLoading = true;
    this.signalRService.clearState();

    try {
      // Connect to SignalR hub
      await this.signalRService.startConnection();
      
      // Start the interview
      await this.signalRService.startInterview(this.selectedResumeId);
      
      this.interviewStarted = true;
      this.isLoading = false;
      
      this.snackBar.open('Interview started! Good luck!', 'Close', {
        duration: 3000,
        panelClass: ['success-snackbar']
      });
    } catch (error) {
      console.error('Error starting interview:', error);
      this.isLoading = false;
      this.snackBar.open('Failed to start interview. Please try again.', 'Close', {
        duration: 5000,
        panelClass: ['error-snackbar']
      });
    }
  }

  async submitAnswer(): Promise<void> {
    if (!this.userAnswer.trim()) {
      this.snackBar.open('Please provide an answer before submitting.', 'Close', {
        duration: 3000,
        panelClass: ['error-snackbar']
      });
      return;
    }

    if (!this.signalRService.isConnected()) {
      this.snackBar.open('Connection lost. Please refresh the page and try again.', 'Close', {
        duration: 5000,
        panelClass: ['error-snackbar']
      });
      return;
    }

    this.isSubmittingAnswer = true;
    console.log('Submitting answer:', this.userAnswer.trim());

    // Show immediate feedback
    this.snackBar.open('Submitting your answer...', '', {
      duration: 2000,
      panelClass: ['info-snackbar']
    });

    // Set a timeout to reset the submission state if no response is received
    const submissionTimeout = setTimeout(() => {
      if (this.isSubmittingAnswer) {
        console.warn('Submission timeout - resetting state');
        this.isSubmittingAnswer = false;
        this.snackBar.open('Submission timeout. Please try again.', 'Close', {
          duration: 5000,
          panelClass: ['error-snackbar']
        });
      }
    }, 30000); // 30 second timeout

    try {
      await this.signalRService.submitAnswer(this.userAnswer.trim());
      // Clear the timeout if submission was successful
      clearTimeout(submissionTimeout);
      console.log('Answer submitted successfully, waiting for server response...');
    } catch (error) {
      console.error('Error submitting answer:', error);
      clearTimeout(submissionTimeout);
      this.isSubmittingAnswer = false;
      this.snackBar.open('Failed to submit answer. Please try again.', 'Close', {
        duration: 5000,
        panelClass: ['error-snackbar']
      });
    }
  }

  private handleInterviewCompleted(data: InterviewCompletedData): void {
    this.isLoading = false;
    this.isSubmittingAnswer = false;
    
    this.snackBar.open(data.message, 'Close', {
      duration: 5000,
      panelClass: ['success-snackbar']
    });

    // Navigate to dashboard after a short delay
    setTimeout(() => {
      this.router.navigate(['/dashboard']);
    }, 3000);
  }

  goBack(): void {
    if (this.interviewStarted) {
      // Show confirmation dialog
      const confirmLeave = confirm('Are you sure you want to leave the interview? Your progress will be lost.');
      if (!confirmLeave) {
        return;
      }
    }
    
    this.signalRService.stopConnection();
    this.router.navigate(['/practice-questions']);
  }

  getDifficultyColor(difficulty: string): string {
    switch (difficulty?.toLowerCase()) {
      case 'easy': return 'success';
      case 'medium': return 'warning';
      case 'hard': return 'danger';
      default: return 'primary';
    }
  }

  getDifficultyIcon(difficulty: string): string {
    switch (difficulty?.toLowerCase()) {
      case 'easy': return 'trending_up';
      case 'medium': return 'trending_flat';
      case 'hard': return 'trending_down';
      default: return 'help';
    }
  }

  isConnected(): boolean {
    return this.signalRService.isConnected();
  }

  canStartInterview(): boolean {
    return !this.isLoading && !this.interviewStarted && this.selectedResumeId !== null && this.userResumes.length > 0;
  }

  canSubmitAnswer(): boolean {
    const canSubmit = this.interviewStarted &&
                     this.currentQuestion !== null &&
                     !this.isSubmittingAnswer &&
                     this.userAnswer?.trim().length > 0;

    // Debug logging
    if (!canSubmit) {
      console.log('Cannot submit answer:', {
        interviewStarted: this.interviewStarted,
        hasCurrentQuestion: this.currentQuestion !== null,
        isSubmittingAnswer: this.isSubmittingAnswer,
        hasAnswer: this.userAnswer?.trim().length > 0,
        answerLength: this.userAnswer?.length || 0
      });
    }

    return canSubmit;
  }

  goToResume(): void {
    this.router.navigate(['/resume']);
  }

  clearAnswer(): void {
    if (this.userAnswer.trim()) {
      this.userAnswer = '';
      this.snackBar.open('Answer cleared', '', {
        duration: 1500,
        panelClass: ['info-snackbar']
      });
    }
  }
}
