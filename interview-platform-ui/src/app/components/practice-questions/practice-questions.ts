import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { CommonModule } from '@angular/common';
import { Question, QuestionService } from '../../services/question.service';
import { ResumeService } from '../../services/resume.service';

@Component({
  selector: 'app-practice-questions',
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatTabsModule,
    MatChipsModule,
    MatProgressBarModule,
    MatSnackBarModule
  ],
  templateUrl: './practice-questions.html',
  styleUrl: './practice-questions.scss'
})
export class PracticeQuestions implements OnInit {
  hrQuestions: Question[] = [];
  technicalQuestions: Question[] = [];
  hrQuestionIndex = 0;
  technicalQuestionIndex = 0;
  currentTab = 0; // 0 for HR, 1 for Technical
  isLoading = false;
  userResumes: any[] = [];
  jobInfo: any = null;
  showAnswer = false;
  practiceMode = 'browse'; // 'browse' or 'practice'
  practiceProgress = 0;
  answeredQuestions: Set<string> = new Set();

  constructor(
    private questionService: QuestionService,
    private resumeService: ResumeService,
    private router: Router,
    private snackBar: MatSnackBar
  ) {
    // Check if we have questions from job description
    const navigation = this.router.getCurrentNavigation();
    if (navigation?.extras?.state) {
      const state = navigation.extras.state;
      if (state['questions']) {
        const questions = state['questions'];
        this.hrQuestions = questions.hrQuestions || [];
        this.technicalQuestions = questions.technicalQuestions || [];
        this.jobInfo = state['jobInfo'];
      }
    }
  }

  ngOnInit(): void {
    this.loadUserResumes();
    // Only generate default questions if we have questions from navigation state
    // Otherwise, show the setup flow
  }

  private loadUserResumes(): void {
    this.resumeService.getUserResumes().subscribe({
      next: (resumes) => {
        this.userResumes = resumes.filter(r => r.isProcessed);
        // If no questions from navigation and no resumes, show setup flow
        if (this.hrQuestions.length === 0 && this.technicalQuestions.length === 0) {
          if (this.userResumes.length > 0) {
            this.generateDefaultQuestions();
          }
        }
      },
      error: (error) => {
        console.error('Error loading resumes:', error);
      }
    });
  }

  private generateDefaultQuestions(): void {
    if (this.userResumes.length > 0) {
      this.isLoading = true;
      const latestResume = this.userResumes[0];
      
      this.questionService.generateQuestions(latestResume.id).subscribe({
        next: (response) => {
          this.hrQuestions = response.hrQuestions || [];
          this.technicalQuestions = response.technicalQuestions || [];
          this.isLoading = false;
        },
        error: (error) => {
          this.isLoading = false;
          this.snackBar.open('Failed to load questions. Please try again.', 'Close', {
            duration: 3000,
            panelClass: ['error-snackbar']
          });
        }
      });
    }
  }

  getCurrentQuestions(): Question[] {
    return this.currentTab === 0 ? this.hrQuestions : this.technicalQuestions;
  }

  getCurrentQuestion(): Question | null {
    const questions = this.getCurrentQuestions();
    const currentIndex = this.getCurrentQuestionIndex();
    return questions.length > currentIndex ? questions[currentIndex] : null;
  }

  getCurrentQuestionIndex(): number {
    return this.currentTab === 0 ? this.hrQuestionIndex : this.technicalQuestionIndex;
  }

  nextQuestion(): void {
    const questions = this.getCurrentQuestions();
    const currentIndex = this.getCurrentQuestionIndex();

    if (currentIndex < questions.length - 1) {
      if (this.currentTab === 0) {
        this.hrQuestionIndex++;
      } else {
        this.technicalQuestionIndex++;
      }
      this.showAnswer = false;
      this.updateProgress();
    }
  }

  previousQuestion(): void {
    const currentIndex = this.getCurrentQuestionIndex();

    if (currentIndex > 0) {
      if (this.currentTab === 0) {
        this.hrQuestionIndex--;
      } else {
        this.technicalQuestionIndex--;
      }
      this.showAnswer = false;
      this.updateProgress();
    }
  }

  onTabChange(index: number): void {
    this.currentTab = index;
    this.showAnswer = false;
    this.updateProgress();
  }

  toggleAnswer(): void {
    this.showAnswer = !this.showAnswer;
    if (this.showAnswer) {
      const currentQuestion = this.getCurrentQuestion();
      if (currentQuestion) {
        this.answeredQuestions.add(currentQuestion.id);
        this.updateProgress();
      }
    }
  }

  markAsAnswered(): void {
    const currentQuestion = this.getCurrentQuestion();
    if (currentQuestion) {
      this.answeredQuestions.add(currentQuestion.id);
      this.updateProgress();
      
      this.snackBar.open('Question marked as practiced!', 'Close', {
        duration: 2000,
        panelClass: ['success-snackbar']
      });
    }
  }

  private updateProgress(): void {
    const totalQuestions = this.hrQuestions.length + this.technicalQuestions.length;
    this.practiceProgress = totalQuestions > 0 ? (this.answeredQuestions.size / totalQuestions) * 100 : 0;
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

  startMockInterview(): void {
    this.router.navigate(['/interview']);
  }

  addJobDescription(): void {
    this.router.navigate(['/job-description']);
  }

  goBack(): void {
    this.router.navigate(['/dashboard']);
  }

  getTotalQuestions(): number {
    return this.hrQuestions.length + this.technicalQuestions.length;
  }

  getAnsweredCount(): number {
    return this.answeredQuestions.size;
  }

  isQuestionAnswered(question: Question): boolean {
    return this.answeredQuestions.has(question.id);
  }

  jumpToQuestion(index: number): void {
    if (this.currentTab === 0) {
      this.hrQuestionIndex = index;
    } else {
      this.technicalQuestionIndex = index;
    }
    this.showAnswer = false;
  }

  resetProgress(): void {
    this.answeredQuestions.clear();
    this.practiceProgress = 0;
    this.hrQuestionIndex = 0;
    this.technicalQuestionIndex = 0;
    this.showAnswer = false;

    this.snackBar.open('Practice progress reset!', 'Close', {
      duration: 2000,
      panelClass: ['success-snackbar']
    });
  }

  hasQuestions(): boolean {
    return this.hrQuestions.length > 0 || this.technicalQuestions.length > 0;
  }

  needsSetup(): boolean {
    return !this.hasQuestions() && this.userResumes.length === 0;
  }

  needsResumeSelection(): boolean {
    return !this.hasQuestions() && this.userResumes.length > 0;
  }

  goToResumeUpload(): void {
    this.router.navigate(['/resume']);
  }

  goToJobDescription(): void {
    this.router.navigate(['/job-description']);
  }

  selectResumeAndContinue(resumeId: number): void {
    this.router.navigate(['/job-description'], {
      queryParams: { resumeId: resumeId }
    });
  }

  canGoNext(): boolean {
    const questions = this.getCurrentQuestions();
    const currentIndex = this.getCurrentQuestionIndex();
    return currentIndex < questions.length - 1;
  }

  canGoPrevious(): boolean {
    const currentIndex = this.getCurrentQuestionIndex();
    return currentIndex > 0;
  }
}
