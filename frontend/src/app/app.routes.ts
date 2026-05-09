import { Routes } from '@angular/router';
import { adminGuard, authGuard, studentGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./features/landing/landing.page').then((m) => m.LandingPage)
  },
  {
    path: 'login',
    loadComponent: () => import('./features/auth/login.page').then((m) => m.LoginPage)
  },
  {
    path: 'register',
    loadComponent: () => import('./features/auth/register.page').then((m) => m.RegisterPage)
  },
  {
    path: 'forgot-password',
    loadComponent: () =>
      import('./features/auth/forgot-password.page').then((m) => m.ForgotPasswordPage)
  },
  {
    path: 'dashboard',
    canActivate: [studentGuard],
    loadComponent: () => import('./features/dashboard/dashboard.page').then((m) => m.DashboardPage)
  },
  {
    path: 'topics',
    canActivate: [studentGuard],
    loadComponent: () => import('./features/topics/topic-search.page').then((m) => m.TopicSearchPage)
  },
  {
    path: 'practice/setup/:topicId',
    canActivate: [studentGuard],
    loadComponent: () =>
      import('./features/practice/practice-setup.page').then((m) => m.PracticeSetupPage)
  },
  {
    path: 'practice/preparation/:sessionId',
    canActivate: [studentGuard],
    loadComponent: () =>
      import('./features/practice/preparation-mode.page').then((m) => m.PreparationModePage)
  },
  {
    path: 'practice/exam/:sessionId',
    canActivate: [studentGuard],
    loadComponent: () => import('./features/practice/real-exam-mode.page').then((m) => m.RealExamModePage)
  },
  {
    path: 'analysis/:sessionId',
    canActivate: [studentGuard],
    loadComponent: () =>
      import('./features/analytics/result-analysis.page').then((m) => m.ResultAnalysisPage)
  },
  {
    path: 'weekly-analysis',
    canActivate: [studentGuard],
    loadComponent: () =>
      import('./features/analytics/weekly-analysis.page').then((m) => m.WeeklyAnalysisPage)
  },
  {
    path: 'admin',
    canActivate: [authGuard, adminGuard],
    loadComponent: () => import('./features/admin/admin-dashboard.page').then((m) => m.AdminDashboardPage)
  },
  { path: '**', redirectTo: '' }
];
