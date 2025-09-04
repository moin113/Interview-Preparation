import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatChipsModule } from '@angular/material/chips';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { CommonModule } from '@angular/common';
import { QuestionService } from '../../services/question.service';
import { ResumeService } from '../../services/resume.service';

@Component({
  selector: 'app-job-description',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatChipsModule,
    MatSnackBarModule
  ],
  templateUrl: './job-description.html',
  styleUrl: './job-description.scss'
})
export class JobDescription implements OnInit {
  jobDescriptionForm!: FormGroup;
  isGenerating = false;
  userResumes: any[] = [];
  selectedResume: any = null;
  isInterviewFlow = false;
  resumeId: number | null = null;
  isFormExpanded = false;

  jobLevels = [
    { value: 'entry', label: 'Entry Level (0-2 years)' },
    { value: 'mid', label: 'Mid Level (3-5 years)' },
    { value: 'senior', label: 'Senior Level (6-10 years)' },
    { value: 'lead', label: 'Lead/Principal (10+ years)' }
  ];

  industries = [
    'Technology',
    'Finance',
    'Healthcare',
    'Education',
    'Retail',
    'Manufacturing',
    'Consulting',
    'Marketing',
    'Sales',
    'Other'
  ];

  constructor(
    private fb: FormBuilder,
    private questionService: QuestionService,
    private resumeService: ResumeService,
    private router: Router,
    private route: ActivatedRoute,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.checkInterviewFlow();
    this.initializeForm();
    this.loadUserResumes();
  }

  private checkInterviewFlow(): void {
    this.isInterviewFlow = this.route.snapshot.queryParams['flow'] === 'interview';
    const resumeIdParam = this.route.snapshot.queryParams['resumeId'];
    if (resumeIdParam) {
      this.resumeId = parseInt(resumeIdParam, 10);
    }
  }

  private initializeForm(): void {
    this.jobDescriptionForm = this.fb.group({
      jobTitle: ['', Validators.required],
      company: ['', Validators.required],
      industry: ['', Validators.required],
      jobLevel: ['', Validators.required],
      jobDescription: ['', [Validators.required, Validators.minLength(100)]],
      keySkills: [''],
      resumeId: ['']
    });
  }

  private loadUserResumes(): void {
    this.resumeService.getUserResumes().subscribe({
      next: (resumes) => {
        this.userResumes = resumes.filter(r => r.isProcessed);
        if (this.userResumes.length > 0) {
          this.selectedResume = this.userResumes[0];
          this.jobDescriptionForm.patchValue({ resumeId: this.selectedResume.id });
        }
      },
      error: (error) => {
        console.error('Error loading resumes:', error);
      }
    });
  }

  onResumeChange(resumeId: number): void {
    this.selectedResume = this.userResumes.find(r => r.id === resumeId);
  }

  generateQuestions(): void {
    if (this.jobDescriptionForm.valid) {
      this.isGenerating = true;
      
      const formData = this.jobDescriptionForm.value;
      const requestData = {
        resumeId: formData.resumeId,
        jobDescription: {
          title: formData.jobTitle,
          company: formData.company,
          industry: formData.industry,
          level: formData.jobLevel,
          description: formData.jobDescription,
          keySkills: formData.keySkills ? formData.keySkills.split(',').map((s: string) => s.trim()) : []
        }
      };

      this.questionService.generateQuestionsWithJobDescription(requestData).subscribe({
        next: (response) => {
          this.isGenerating = false;
          this.snackBar.open('Questions generated successfully!', 'Close', {
            duration: 3000,
            panelClass: ['success-snackbar']
          });
          
          if (this.isInterviewFlow) {
            // Navigate to interview component (to be created)
            this.router.navigate(['/practice-questions'], {
              state: {
                questions: response,
                jobInfo: {
                  title: formData.jobTitle,
                  company: formData.company,
                  industry: formData.industry
                },
                isInterview: true
              }
            });
          } else {
            // Navigate to practice questions with the generated questions
            this.router.navigate(['/practice-questions'], {
              state: {
                questions: response,
                jobInfo: {
                  title: formData.jobTitle,
                  company: formData.company,
                  industry: formData.industry
                }
              }
            });
          }
        },
        error: (error) => {
          this.isGenerating = false;
          const errorMessage = error.error?.message || 'Failed to generate questions. Please try again.';
          this.snackBar.open(errorMessage, 'Close', {
            duration: 5000,
            panelClass: ['error-snackbar']
          });
        }
      });
    } else {
      this.markFormGroupTouched();
    }
  }

  private markFormGroupTouched(): void {
    Object.keys(this.jobDescriptionForm.controls).forEach(key => {
      const control = this.jobDescriptionForm.get(key);
      control?.markAsTouched();
    });
  }

  goBack(): void {
    this.router.navigate(['/dashboard']);
  }

  uploadResume(): void {
    this.router.navigate(['/resume']);
  }

  getErrorMessage(fieldName: string): string {
    const control = this.jobDescriptionForm.get(fieldName);
    if (control?.hasError('required')) {
      return `${this.getFieldLabel(fieldName)} is required`;
    }
    if (control?.hasError('minlength')) {
      const minLength = control.errors?.['minlength']?.requiredLength;
      return `${this.getFieldLabel(fieldName)} must be at least ${minLength} characters`;
    }
    return '';
  }

  private getFieldLabel(fieldName: string): string {
    const labels: { [key: string]: string } = {
      jobTitle: 'Job Title',
      company: 'Company',
      industry: 'Industry',
      jobLevel: 'Job Level',
      jobDescription: 'Job Description',
      keySkills: 'Key Skills'
    };
    return labels[fieldName] || fieldName;
  }

  getCharacterCount(): number {
    return this.jobDescriptionForm.get('jobDescription')?.value?.length || 0;
  }

  isFormValid(): boolean {
    return this.jobDescriptionForm.valid && this.selectedResume;
  }

  expandForm(): void {
    this.isFormExpanded = true;
  }

  collapseForm(): void {
    this.isFormExpanded = false;
  }
}
