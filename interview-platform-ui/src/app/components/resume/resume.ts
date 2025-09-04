import { Component, OnInit } from '@angular/core';
import { Router, ActivatedRoute } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { CommonModule } from '@angular/common';
import { ResumeService } from '../../services/resume.service';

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

@Component({
  selector: 'app-resume',
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatProgressBarModule,
    MatSnackBarModule
  ],
  templateUrl: './resume.html',
  styleUrl: './resume.scss'
})
export class Resume implements OnInit {
  selectedFile: File | null = null;
  isUploading = false;
  uploadProgress = 0;
  userResumes: ResumeData[] = [];
  isLoading = false;
  isInterviewFlow = false;

  constructor(
    private resumeService: ResumeService,
    private router: Router,
    private route: ActivatedRoute,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.checkInterviewFlow();
    this.loadUserResumes();
  }

  private checkInterviewFlow(): void {
    this.isInterviewFlow = this.route.snapshot.queryParams['flow'] === 'interview';
  }

  onFileSelected(event: any): void {
    const file = event.target.files[0];
    if (file) {
      // Validate file type
      const allowedTypes = ['application/pdf', 'application/vnd.openxmlformats-officedocument.wordprocessingml.document'];
      if (!allowedTypes.includes(file.type)) {
        this.snackBar.open('Please select a PDF or DOCX file', 'Close', {
          duration: 3000,
          panelClass: ['error-snackbar']
        });
        return;
      }

      // Validate file size (10MB limit)
      const maxSize = 10 * 1024 * 1024; // 10MB in bytes
      if (file.size > maxSize) {
        this.snackBar.open('File size must be less than 10MB', 'Close', {
          duration: 3000,
          panelClass: ['error-snackbar']
        });
        return;
      }

      this.selectedFile = file;
    }
  }

  uploadResume(): void {
    if (!this.selectedFile) {
      this.snackBar.open('Please select a file first', 'Close', {
        duration: 3000,
        panelClass: ['error-snackbar']
      });
      return;
    }

    this.isUploading = true;
    this.uploadProgress = 0;

    // Simulate progress for better UX
    const progressInterval = setInterval(() => {
      if (this.uploadProgress < 90) {
        this.uploadProgress += 10;
      }
    }, 200);

    this.resumeService.uploadResume(this.selectedFile).subscribe({
      next: (response) => {
        clearInterval(progressInterval);
        this.uploadProgress = 100;
        
        setTimeout(() => {
          this.isUploading = false;
          this.uploadProgress = 0;
          this.selectedFile = null;
          
          this.snackBar.open('Resume uploaded successfully!', 'Close', {
            duration: 3000,
            panelClass: ['success-snackbar']
          });
          
          this.loadUserResumes();
          
          // Reset file input
          const fileInput = document.getElementById('fileInput') as HTMLInputElement;
          if (fileInput) {
            fileInput.value = '';
          }
        }, 500);
      },
      error: (error) => {
        clearInterval(progressInterval);
        this.isUploading = false;
        this.uploadProgress = 0;
        
        const errorMessage = error.error?.message || 'Failed to upload resume. Please try again.';
        this.snackBar.open(errorMessage, 'Close', {
          duration: 5000,
          panelClass: ['error-snackbar']
        });
      }
    });
  }

  private loadUserResumes(): void {
    this.isLoading = true;
    this.resumeService.getUserResumes().subscribe({
      next: (resumes) => {
        this.userResumes = resumes;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading resumes:', error);
        this.isLoading = false;
      }
    });
  }

  deleteResume(resumeId: number): void {
    if (confirm('Are you sure you want to delete this resume?')) {
      this.resumeService.deleteResume(resumeId).subscribe({
        next: () => {
          this.snackBar.open('Resume deleted successfully', 'Close', {
            duration: 3000,
            panelClass: ['success-snackbar']
          });
          this.loadUserResumes();
        },
        error: (error) => {
          const errorMessage = error.error?.message || 'Failed to delete resume';
          this.snackBar.open(errorMessage, 'Close', {
            duration: 3000,
            panelClass: ['error-snackbar']
          });
        }
      });
    }
  }

  getFileIcon(fileName: string): string {
    const extension = fileName.split('.').pop()?.toLowerCase();
    return extension === 'pdf' ? 'picture_as_pdf' : 'description';
  }

  formatFileSize(bytes: number): string {
    if (bytes === 0) return '0 Bytes';
    const k = 1024;
    const sizes = ['Bytes', 'KB', 'MB', 'GB'];
    const i = Math.floor(Math.log(bytes) / Math.log(k));
    return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
  }

  triggerFileInput(): void {
    const fileInput = document.getElementById('fileInput') as HTMLInputElement;
    if (fileInput) {
      fileInput.click();
    }
  }

  selectResumeForInterview(resume: ResumeData): void {
    if (this.isInterviewFlow) {
      // Navigate to job description with resume ID
      this.router.navigate(['/job-description'], {
        queryParams: {
          flow: 'interview',
          resumeId: resume.id
        }
      });
    }
  }

  goBack(): void {
    if (this.isInterviewFlow) {
      this.router.navigate(['/dashboard']);
    } else {
      this.router.navigate(['/dashboard']);
    }
  }
}
