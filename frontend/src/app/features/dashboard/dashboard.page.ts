import { Component, OnInit, computed, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { DashboardAnalytics } from '../../core/models/practice.models';
import { AuthService } from '../../core/services/auth.service';
import { PracticeApiService } from '../../core/services/practice-api.service';
import { TopNavComponent } from '../../shared/top-nav.component';

@Component({
  selector: 'app-dashboard-page',
  imports: [RouterLink, TopNavComponent],
  template: `
    <main class="page-shell">
      <app-top-nav />
      <section class="container-narrow py-5">
        <div class="mb-5 grid gap-3 sm:grid-cols-[1fr_auto] sm:items-end">
          <div>
            <p class="eyebrow">Dashboard</p>
            <h1 class="mt-1 text-3xl font-black text-white">Welcome, {{ auth.user()?.displayName }}</h1>
            <p class="mt-2 text-sm text-zinc-400">Your practice signal, weak areas, and next actions in one place.</p>
          </div>
          <div class="grid gap-2 sm:grid-cols-2">
            <a routerLink="/topics" class="btn btn-primary grid place-items-center">Start practice</a>
            <a routerLink="/weekly-analysis" class="btn btn-secondary grid place-items-center">Weekly analysis</a>
          </div>
        </div>

        @if (loading()) {
          <div class="grid gap-3 sm:grid-cols-2 lg:grid-cols-4">
            @for (item of [1, 2, 3, 4]; track item) {
              <div class="panel metric-card p-4">
                <div class="skeleton h-4 w-24 rounded"></div>
                <div class="skeleton mt-3 h-8 w-16 rounded"></div>
              </div>
            }
          </div>
        }

        <div class="grid gap-3 sm:grid-cols-2 lg:grid-cols-4">
          @for (metric of metrics(); track metric.label) {
            <article class="panel metric-card p-4">
              <p class="text-sm text-zinc-400">{{ metric.label }}</p>
              <p class="mt-2 text-2xl font-black text-white">{{ metric.value }}</p>
            </article>
          }
        </div>

        <div class="mt-5 grid gap-4 lg:grid-cols-[1fr_0.85fr]">
          <section class="panel p-4">
            <h2 class="text-lg font-black text-white">Recent sessions</h2>
            <div class="mt-4 space-y-3">
              @for (session of analytics()?.recentSessions || []; track session.sessionId) {
                <div class="flex items-center justify-between rounded-lg bg-white/[0.04] p-3">
                  <div>
                    <p class="font-bold text-white">{{ session.topicName }}</p>
                    <p class="text-sm text-zinc-400">{{ session.mode }} | {{ formatTime(session.totalSeconds) }}</p>
                  </div>
                  <a [routerLink]="['/analysis', session.sessionId]" class="text-sm font-black text-[#20d6b5]">
                    {{ session.score }}/{{ session.totalQuestions }}
                  </a>
                </div>
              } @empty {
                <p class="text-sm text-zinc-400">Complete a session to see history.</p>
              }
            </div>
          </section>

          <section class="panel p-4">
            <h2 class="text-lg font-black text-white">Performance focus</h2>
            <p class="mt-3 text-sm leading-6 text-zinc-300">{{ analytics()?.weeklyGrowthSummary }}</p>
            <div class="mt-4 grid gap-3">
              <div class="rounded-lg bg-white/[0.04] p-3">
                <p class="text-sm text-zinc-400">Most mistakes</p>
                <p class="mt-1 font-black text-white">{{ analytics()?.mostMistakesArea || 'No mistakes yet' }}</p>
              </div>
              <div class="rounded-lg bg-white/[0.04] p-3">
                <p class="text-sm text-zinc-400">Average speed</p>
                <p class="mt-1 font-black text-white">{{ analytics()?.averageSecondsPerQuestion || 0 }}s/question</p>
              </div>
            </div>
          </section>
        </div>

        <div class="mt-5 grid gap-4 lg:grid-cols-2">
          <section class="panel p-4">
            <h2 class="text-lg font-black text-white">Weak topics</h2>
            <div class="mt-4 space-y-3">
              @for (topic of analytics()?.weakTopics || []; track topic.topicName) {
                <div class="rounded-lg bg-white/[0.04] p-3">
                  <div class="flex items-center justify-between">
                    <p class="font-bold text-white">{{ topic.topicName }}</p>
                    <p class="font-black text-red-200">{{ topic.accuracyPercent }}%</p>
                  </div>
                  <p class="mt-1 text-sm text-zinc-400">{{ topic.wrongCount }} mistakes | {{ topic.averageSecondsPerQuestion }}s avg</p>
                </div>
              } @empty {
                <p class="text-sm text-zinc-400">No weak topics yet.</p>
              }
            </div>
          </section>

          <section class="panel p-4">
            <h2 class="text-lg font-black text-white">Strong topics</h2>
            <div class="mt-4 space-y-3">
              @for (topic of analytics()?.strongTopics || []; track topic.topicName) {
                <div class="rounded-lg bg-white/[0.04] p-3">
                  <div class="flex items-center justify-between">
                    <p class="font-bold text-white">{{ topic.topicName }}</p>
                    <p class="font-black text-[#6ff3dd]">{{ topic.accuracyPercent }}%</p>
                  </div>
                  <p class="mt-1 text-sm text-zinc-400">{{ topic.correctCount }}/{{ topic.totalQuestions }} correct</p>
                </div>
              } @empty {
                <p class="text-sm text-zinc-400">Strong topics will appear after consistent accuracy.</p>
              }
            </div>
          </section>
        </div>

        @if (error()) {
          <p class="mt-5 rounded-lg border border-red-500/30 bg-red-500/10 p-3 text-sm text-red-200">{{ error() }}</p>
        }
      </section>
    </main>
  `
})
export class DashboardPage implements OnInit {
  readonly analytics = signal<DashboardAnalytics | null>(null);
  readonly loading = signal(true);
  readonly error = signal('');
  readonly metrics = computed(() => {
    const data = this.analytics();
    return [
      { label: 'Questions solved', value: `${data?.totalQuestionsSolved ?? 0}` },
      { label: 'Accuracy', value: `${data?.accuracyPercent ?? 0}%` },
      { label: 'Streak', value: `${data?.practiceStreakDays ?? 0} days` },
      { label: 'Weak topics', value: `${data?.weakTopics.length ?? 0}` }
    ];
  });

  constructor(
    readonly auth: AuthService,
    private readonly practiceApi: PracticeApiService
  ) {}

  ngOnInit(): void {
    this.practiceApi.getDashboardAnalytics().subscribe({
      next: (response) => {
        this.analytics.set(response.data);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(err.error?.error ?? 'Unable to load dashboard analytics.');
        this.loading.set(false);
      }
    });
  }

  formatTime(seconds: number): string {
    const mins = Math.floor(seconds / 60).toString().padStart(2, '0');
    const secs = Math.floor(seconds % 60).toString().padStart(2, '0');
    return `${mins}:${secs}`;
  }
}
