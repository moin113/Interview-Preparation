import { Component, OnInit } from '@angular/core';
import { RouterOutlet, Router, NavigationEnd } from '@angular/router';
import { CommonModule } from '@angular/common';
import { Footer } from './components/footer/footer';
import { AuthService } from './services/auth.service';
import { filter } from 'rxjs/operators';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, CommonModule, Footer],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App implements OnInit {
  title = 'InterviewAI Platform';
  showFooter = false;
  isLoggedIn = false;

  constructor(
    private router: Router,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    // Subscribe to authentication state
    this.authService.currentUser$.subscribe(user => {
      this.isLoggedIn = !!user;
      this.updateFooterVisibility();
    });

    // Subscribe to route changes
    this.router.events.pipe(
      filter(event => event instanceof NavigationEnd)
    ).subscribe((event: NavigationEnd) => {
      this.updateFooterVisibility();
    });
  }

  private updateFooterVisibility(): void {
    const currentUrl = this.router.url;
    const publicRoutes = ['/', '/home', '/login'];
    const isPublicRoute = publicRoutes.includes(currentUrl);

    // Show footer on authenticated pages (not public routes and user is logged in)
    this.showFooter = !isPublicRoute && this.isLoggedIn;
  }
}
