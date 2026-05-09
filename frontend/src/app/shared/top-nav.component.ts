import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../core/services/auth.service';
import { LanguageService } from '../core/services/language.service';

@Component({
  selector: 'app-top-nav',
  imports: [RouterLink],
  template: `
    <header class="container-narrow flex flex-wrap items-center justify-between gap-3 py-3 sm:py-4">
      <a routerLink="/" class="flex items-center gap-3 text-lg font-black tracking-[0] text-white">
        <span class="brand-mark">A</span>
        <span>ASPIRANT</span>
      </a>
      <nav class="scroll-row max-w-full">
        @if (auth.isAuthenticated()) {
          @if (auth.hasRole('Admin')) {
            <a routerLink="/admin" class="btn btn-secondary grid min-w-[96px] place-items-center">Admin</a>
          } @else {
            <a routerLink="/dashboard" class="btn btn-secondary grid min-w-[112px] place-items-center">{{ lang.t('dashboard') }}</a>
            <a routerLink="/topics" class="btn btn-secondary grid min-w-[96px] place-items-center">{{ lang.t('topics') }}</a>
          }
          <button type="button" class="btn btn-secondary min-w-[96px]" (click)="auth.logout()">{{ lang.t('logout') }}</button>
        } @else {
          <a routerLink="/login" class="btn btn-secondary grid min-w-[88px] place-items-center">{{ lang.t('login') }}</a>
          <a routerLink="/register" class="btn btn-primary grid min-w-[88px] place-items-center">{{ lang.t('start') }}</a>
        }
        <button type="button" class="btn btn-secondary min-w-[72px]" (click)="lang.toggle()">
          {{ lang.isHindi() ? 'EN' : 'हिंदी' }}
        </button>
      </nav>
    </header>
  `
})
export class TopNavComponent {
  constructor(
    readonly auth: AuthService,
    readonly lang: LanguageService
  ) {}
}
