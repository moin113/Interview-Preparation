import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { CommonModule } from '@angular/common';
import { AuthService, User } from '../../services/auth.service';
import { UpgradeDialog } from '../upgrade-dialog/upgrade-dialog';

@Component({
  selector: 'app-upgrade',
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatSnackBarModule,
    MatDialogModule
  ],
  templateUrl: './upgrade.html',
  styleUrl: './upgrade.scss'
})
export class Upgrade implements OnInit {
  user: User | null = null;
  isCurrentlyPro = false;

  constructor(
    private router: Router,
    private snackBar: MatSnackBar,
    private authService: AuthService,
    private dialog: MatDialog
  ) {}

  ngOnInit(): void {
    this.authService.currentUser$.subscribe(user => {
      this.user = user;
      this.isCurrentlyPro = user?.subscriptionLevel === 1;
    });
  }

  upgradeToPro(): void {
    if (this.isCurrentlyPro) {
      this.snackBar.open('You are already a Pro user!', 'Close', {
        duration: 3000,
        panelClass: ['info-snackbar']
      });
      return;
    }

    const dialogRef = this.dialog.open(UpgradeDialog, {
      width: '500px',
      data: {
        plan: 'Pro',
        price: '$19/month',
        features: [
          'Unlimited mock interviews',
          'Advanced AI evaluation',
          'Detailed progress tracking',
          'Industry-specific questions',
          'Audio recording & analysis',
          'Priority support'
        ]
      }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result === 'upgrade') {
        this.processUpgrade();
      }
    });
  }

  private processUpgrade(): void {
    // This is a placeholder for the actual payment integration
    // In a real implementation, this would redirect to Stripe, PayPal, etc.

    this.snackBar.open(
      'Payment gateway integration coming soon! This is a demo placeholder. For demo purposes, your account has been upgraded to Pro.',
      'Close',
      {
        duration: 8000,
        horizontalPosition: 'center',
        verticalPosition: 'top',
        panelClass: ['success-snackbar']
      }
    );

    // For demo purposes, simulate upgrade
    setTimeout(() => {
      this.router.navigate(['/dashboard']);
    }, 2000);
  }

  goBack(): void {
    this.router.navigate(['/dashboard']);
  }
}
