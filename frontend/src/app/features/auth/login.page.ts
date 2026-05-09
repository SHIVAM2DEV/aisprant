import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { TopNavComponent } from '../../shared/top-nav.component';

@Component({
  selector: 'app-login-page',
  imports: [ReactiveFormsModule, RouterLink, TopNavComponent],
  template: `
    <main class="page-shell">
      <app-top-nav />
      <section class="container-narrow grid min-h-[72vh] place-items-center">
        <form class="panel w-full max-w-md p-5 sm:p-6" [formGroup]="form" (ngSubmit)="submit()">
          <div class="flex items-center gap-3">
            <span class="brand-mark">A</span>
            <div>
              <h1 class="text-2xl font-black text-white">Login</h1>
              <p class="mt-1 text-sm text-zinc-400">Jump back into ASPIRANT.</p>
            </div>
          </div>

          <label class="mt-6 block text-sm font-bold text-zinc-300">UserID</label>
          <input class="field mt-2" formControlName="userId" autocomplete="username" />

          <div class="mt-4 flex items-center justify-between gap-3">
            <label class="block text-sm font-bold text-zinc-300">Password</label>
            <a routerLink="/forgot-password" class="text-sm font-bold text-[#20d6b5]">Forgot?</a>
          </div>
          <div class="mt-2 grid grid-cols-[1fr_auto] gap-2">
            <input
              class="field"
              [type]="showPassword() ? 'text' : 'password'"
              formControlName="password"
              autocomplete="current-password"
            />
            <button class="btn btn-secondary min-w-[92px]" type="button" (click)="showPassword.set(!showPassword())">
              {{ showPassword() ? 'Hide' : 'Show' }}
            </button>
          </div>

          @if (error()) {
            <p class="mt-4 rounded-lg border border-red-500/30 bg-red-500/10 p-3 text-sm text-red-200">{{ error() }}</p>
          }

          <button class="btn btn-primary mt-6 w-full" type="submit" [disabled]="form.invalid || loading()">
            {{ loading() ? 'Logging in...' : 'Login' }}
          </button>

          <p class="mt-5 text-center text-sm text-zinc-400">
            New here?
            <a routerLink="/register" class="font-bold text-[#20d6b5]">Create account</a>
          </p>
        </form>
      </section>
    </main>
  `
})
export class LoginPage {
  private readonly fb = inject(FormBuilder);
  readonly loading = signal(false);
  readonly error = signal('');
  readonly showPassword = signal(false);
  readonly form = this.fb.nonNullable.group({
    userId: ['', [Validators.required, Validators.minLength(4)]],
    password: ['', [Validators.required, Validators.minLength(8)]]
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
    this.auth.login(this.form.getRawValue()).subscribe({
      next: (response) => this.router.navigateByUrl(response.data.role === 'Admin' ? '/admin' : '/dashboard'),
      error: (err) => {
        this.error.set(err.error?.error ?? 'Login failed.');
        this.loading.set(false);
      }
    });
  }
}
