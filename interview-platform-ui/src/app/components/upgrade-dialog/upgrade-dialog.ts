import { Component, Inject } from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { CommonModule } from '@angular/common';

export interface UpgradeDialogData {
  plan: string;
  price: string;
  features: string[];
  currentPlan?: string;
  remainingInterviews?: number;
}

@Component({
  selector: 'app-upgrade-dialog',
  imports: [
    CommonModule,
    MatDialogModule,
    MatButtonModule,
    MatIconModule
  ],
  templateUrl: './upgrade-dialog.html',
  styleUrl: './upgrade-dialog.scss'
})
export class UpgradeDialog {

  constructor(
    public dialogRef: MatDialogRef<UpgradeDialog>,
    @Inject(MAT_DIALOG_DATA) public data: UpgradeDialogData
  ) {}

  onCancel(): void {
    this.dialogRef.close();
  }

  onUpgrade(): void {
    // In a real implementation, this would redirect to payment gateway
    // For now, it's just a placeholder
    this.dialogRef.close('upgrade');
  }

  onViewPricing(): void {
    this.dialogRef.close('view-pricing');
  }
}
