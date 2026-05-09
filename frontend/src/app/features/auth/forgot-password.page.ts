import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { TopNavComponent } from '../../shared/top-nav.component';

@Component({
  selector: 'app-forgot-password-page',
  imports: [ReactiveFormsModule, RouterLink, TopNavComponent],
  template: `
    <main class="page-shell">
      <app-top-nav />
      <section class="container-narrow grid min-h-[72vh] place-items-center">
        <form class="panel w-full max-w-md p-5 sm:p-6" [formGroup]="form" (ngSubmit)="submit()">
          <div class="flex items-center gap-3">
            <span class="brand-mark">A</span>
            <div>
              <h1 class="text-2xl font-black text-white">Reset password</h1>
              <p class="mt-1 text-sm text-zinc-400">Verify your account and choose a new password.</p>
            </div>
          </div>

          <label class="mt-6 block text-sm font-bold text-zinc-300">UserID</label>
          <input class="field mt-2" formControlName="userId" autocomplete="username" />

          <label class="mt-4 block text-sm font-bold text-zinc-300">Display name</label>
          <input class="field mt-2" formControlName="displayName" autocomplete="name" />

          <label class="mt-4 block text-sm font-bold text-zinc-300">New password</label>
          <div class="mt-2 grid grid-cols-[1fr_auto] gap-2">
            <input
              class="field"
              [type]="showPassword() ? 'text' : 'password'"
              formControlName="newPassword"
              autocomplete="new-password"
            />
            <button class="btn btn-secondary min-w-[92px]" type="button" (click)="showPassword.set(!showPassword())">
              {{ showPassword() ? 'Hide' : 'Show' }}
            </button>
          </div>

          @if (message()) {
            <p class="mt-4 rounded-lg border border-[#20d6b5]/30 bg-[#20d6b5]/10 p-3 text-sm text-[#6ff3dd]">
              {{ message() }}
            </p>
          }

          @if (error()) {
            <p class="mt-4 rounded-lg border border-red-500/30 bg-red-500/10 p-3 text-sm text-red-200">{{ error() }}</p>
          }

          <button class="btn btn-primary mt-6 w-full" type="submit" [disabled]="form.invalid || loading()">
            {{ loading() ? 'Resetting...' : 'Reset password' }}
          </button>

          <p class="mt-5 text-center text-sm text-zinc-400">
            Remembered it?
            <a routerLink="/login" class="font-bold text-[#20d6b5]">Login</a>
          </p>
        </form>
      </section>
    </main>
  `
})
export class ForgotPasswordPage {
  private readonly fb = inject(FormBuilder);
  readonly loading = signal(false);
  readonly error = signal('');
  readonly message = signal('');
  readonly showPassword = signal(false);
  readonly form = this.fb.nonNullable.group({
    userId: ['', [Validators.required, Validators.minLength(4)]],
    displayName: ['', [Validators.required, Validators.minLength(2)]],
    newPassword: ['', [Validators.required, Validators.minLength(8)]]
  });

  constructor(
    private readonly auth: AuthService,
    private readonly router: Router
  ) {}

  submit(): void {
    if (this.form.invalid) {
      return;
    }

    this.loading.set(true);
    this.error.set('');
    this.message.set('');
    this.auth.forgotPassword(this.form.getRawValue()).subscribe({
      next: (response) => {
        this.message.set(response.message || 'Password reset successfully.');
        this.loading.set(false);
        setTimeout(() => this.router.navigateByUrl('/login'), 900);
      },
      error: (err) => {
        this.error.set(err.error?.error ?? 'Unable to reset password.');
        this.loading.set(false);
      }
    });
  }
}
