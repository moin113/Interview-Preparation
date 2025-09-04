import { Routes } from '@angular/router';
import { Home } from './components/home/home';
import { Login } from './components/login/login';
import { Dashboard } from './components/dashboard/dashboard';
import { Upgrade } from './components/upgrade/upgrade';
import { Resume } from './components/resume/resume';
import { JobDescription } from './components/job-description/job-description';
import { PracticeQuestions } from './components/practice-questions/practice-questions';
import { Interview } from './components/interview/interview';
import { AuthGuard, GuestGuard } from './guards/auth.guard';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'home', component: Home },
  { path: 'login', component: Login, canActivate: [GuestGuard] },
  { path: 'dashboard', component: Dashboard, canActivate: [AuthGuard] },
  { path: 'upgrade', component: Upgrade, canActivate: [AuthGuard] },
  { path: 'resume', component: Resume, canActivate: [AuthGuard] },
  { path: 'job-description', component: JobDescription, canActivate: [AuthGuard] },
  { path: 'practice-questions', component: PracticeQuestions, canActivate: [AuthGuard] },
  { path: 'interview', component: Interview, canActivate: [AuthGuard] },
  { path: 'history', loadComponent: () => import('./components/history/history').then(m => m.History), canActivate: [AuthGuard] },
  { path: '**', redirectTo: '/' }
];
