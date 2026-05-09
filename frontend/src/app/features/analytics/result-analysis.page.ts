import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { SessionAnalytics } from '../../core/models/practice.models';
import { PracticeApiService } from '../../core/services/practice-api.service';
import { TopNavComponent } from '../../shared/top-nav.component';

@Component({
  selector: 'app-result-analysis-page',
  imports: [CommonModule, RouterLink, TopNavComponent],
  template: `
    <main class="page-shell">
      <app-top-nav />
      <section class="container-narrow py-5">
        <a routerLink="/dashboard" class="text-sm font-bold text-[#20d6b5]">Back to dashboard</a>

        @if (analytics()) {
          <div class="mt-5">
            <p class="text-sm font-bold text-[#20d6b5]">{{ analytics()?.mode }}</p>
            <h1 class="mt-1 text-3xl font-black text-white">Result analysis</h1>
          </div>

          <div class="mt-5 grid gap-3 sm:grid-cols-3">
            <article class="panel p-4">
              <p class="text-sm text-zinc-400">Accuracy</p>
              <p class="mt-2 text-2xl font-black text-white">{{ analytics()?.accuracyPercent }}%</p>
            </article>
            <article class="panel p-4">
              <p class="text-sm text-zinc-400">Average speed</p>
              <p class="mt-2 text-2xl font-black text-white">{{ analytics()?.averageSecondsPerQuestion }}s</p>
            </article>
            <article class="panel p-4">
              <p class="text-sm text-zinc-400">Most mistakes</p>
              <p class="mt-2 text-2xl font-black text-white">{{ analytics()?.mostMistakesArea }}</p>
            </article>
          </div>

          <div class="mt-5 grid gap-4 lg:grid-cols-3">
            <section class="panel p-4">
              <h2 class="text-lg font-black text-white">Strong topics</h2>
              <ng-container *ngTemplateOutlet="topicList; context: { topics: analytics()?.strongTopics }" />
            </section>

            <section class="panel p-4">
              <h2 class="text-lg font-black text-white">Weak topics</h2>
              <ng-container *ngTemplateOutlet="topicList; context: { topics: analytics()?.weakTopics }" />
            </section>

            <section class="panel p-4">
              <h2 class="text-lg font-black text-white">Needs improvement</h2>
              <ng-container *ngTemplateOutlet="topicList; context: { topics: analytics()?.topicsNeedingImprovement }" />
            </section>
          </div>
        }

        <ng-template #topicList let-topics="topics">
          <div class="mt-4 space-y-3">
            @for (topic of topics || []; track topic.topicName) {
              <div class="rounded-lg bg-white/[0.04] p-3">
                <div class="flex items-center justify-between">
                  <p class="font-bold text-white">{{ topic.topicName }}</p>
                  <p class="font-black text-[#6ff3dd]">{{ topic.accuracyPercent }}%</p>
                </div>
                <p class="mt-1 text-sm text-zinc-400">
                  {{ topic.correctCount }}/{{ topic.totalQuestions }} correct | {{ topic.averageSecondsPerQuestion }}s avg
                </p>
              </div>
            } @empty {
              <p class="text-sm text-zinc-400">Nothing to show yet.</p>
            }
          </div>
        </ng-template>

        @if (error()) {
          <p class="mt-5 rounded-lg border border-red-500/30 bg-red-500/10 p-3 text-sm text-red-200">{{ error() }}</p>
        }
      </section>
    </main>
  `
})
export class ResultAnalysisPage implements OnInit {
  readonly analytics = signal<SessionAnalytics | null>(null);
  readonly error = signal('');

  constructor(
    private readonly route: ActivatedRoute,
    private readonly practiceApi: PracticeApiService
  ) {}

  ngOnInit(): void {
    const sessionId = this.route.snapshot.paramMap.get('sessionId');
    if (!sessionId) {
      this.error.set('Session is missing.');
      return;
    }

    this.practiceApi.getSessionAnalytics(sessionId).subscribe({
      next: (response) => this.analytics.set(response.data),
      error: (err) => this.error.set(err.error?.error ?? 'Unable to load result analysis.')
    });
  }
}
