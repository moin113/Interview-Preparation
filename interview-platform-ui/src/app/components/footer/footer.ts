import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-footer',
  imports: [
    CommonModule,
    MatIconModule,
    MatButtonModule
  ],
  templateUrl: './footer.html',
  styleUrl: './footer.scss'
})
export class Footer {
  currentYear = new Date().getFullYear();

  constructor(private router: Router) {}

  navigateToHome(): void {
    this.router.navigate(['/']);
  }

  navigateToDashboard(): void {
    this.router.navigate(['/dashboard']);
  }

  navigateToResume(): void {
    this.router.navigate(['/resume']);
  }

  navigateToPractice(): void {
    this.router.navigate(['/practice-questions']);
  }

  navigateToUpgrade(): void {
    this.router.navigate(['/upgrade']);
  }

  openExternalLink(url: string): void {
    window.open(url, '_blank');
  }
}
