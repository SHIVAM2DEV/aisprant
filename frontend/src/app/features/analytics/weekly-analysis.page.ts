import { Component, OnInit, computed, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { WeeklyReport } from '../../core/models/practice.models';
import { PracticeApiService } from '../../core/services/practice-api.service';
import { TopNavComponent } from '../../shared/top-nav.component';

@Component({
  selector: 'app-weekly-analysis-page',
  imports: [RouterLink, TopNavComponent],
  template: `
    <main class="page-shell">
      <app-top-nav />
      <section class="container-narrow py-5">
        <div class="mb-5 flex flex-col gap-3 sm:flex-row sm:items-end sm:justify-between">
          <div>
            <a routerLink="/dashboard" class="text-sm font-bold text-[#20d6b5]">Back to dashboard</a>
            <h1 class="mt-2 text-3xl font-black text-white">Weekly analysis</h1>
            <p class="mt-2 text-sm text-zinc-400">
              {{ report()?.weekStartDate }} to {{ report()?.weekEndDate }}
            </p>
          </div>
          <a routerLink="/topics" class="btn btn-primary grid place-items-center">Practice now</a>
        </div>

        @if (report()) {
          <div class="grid gap-3 sm:grid-cols-3">
            <article class="panel p-4">
              <p class="text-sm text-zinc-400">Questions solved</p>
              <p class="mt-2 text-2xl font-black text-white">{{ report()?.totalQuestionsSolved }}</p>
            </article>
            <article class="panel p-4">
              <p class="text-sm text-zinc-400">Accuracy trend</p>
              <p class="mt-2 text-2xl font-black text-white">{{ report()?.accuracyTrendPercent }}%</p>
            </article>
            <article class="panel p-4">
              <p class="text-sm text-zinc-400">Time spent</p>
              <p class="mt-2 text-2xl font-black text-white">{{ formatTime(report()?.totalPracticeSeconds || 0) }}</p>
            </article>
          </div>

          <section class="panel mt-5 p-4">
            <div class="flex items-center justify-between">
              <h2 class="text-lg font-black text-white">Improvement graph</h2>
              <p class="text-sm text-zinc-400">{{ activeDays() }} active days</p>
            </div>
            <div class="mt-4 overflow-x-auto pb-2">
              <div class="grid min-w-[620px] grid-cols-7 gap-2">
                @for (point of report()?.improvementGraph || []; track point.date) {
                  <div class="rounded-lg bg-white/[0.04] p-2">
                    <div class="flex h-28 items-end">
                      <div
                        class="w-full rounded-md bg-[#20d6b5]"
                        [style.height.%]="barHeight(point.accuracyPercent)"
                      ></div>
                    </div>
                    <p class="mt-2 text-center text-xs font-bold text-white">{{ shortDay(point.date) }}</p>
                    <p class="text-center text-xs text-zinc-400">{{ point.accuracyPercent }}%</p>
                  </div>
                }
              </div>
            </div>
          </section>

          <div class="mt-5 grid gap-4 lg:grid-cols-2">
            <section class="panel p-4">
              <h2 class="text-lg font-black text-white">Topic-wise progress</h2>
              <div class="mt-4 space-y-3">
                @for (topic of report()?.topicProgress || []; track topic.topicName) {
                  <div class="rounded-lg bg-white/[0.04] p-3">
                    <div class="flex items-center justify-between">
                      <p class="font-bold text-white">{{ topic.topicName }}</p>
                      <p class="font-black text-[#6ff3dd]">{{ topic.accuracyPercent }}%</p>
                    </div>
                    <div class="mt-2 h-2 overflow-hidden rounded-full bg-white/10">
                      <div class="h-full bg-[#20d6b5]" [style.width.%]="topic.accuracyPercent"></div>
                    </div>
                    <p class="mt-2 text-sm text-zinc-400">
                      {{ topic.correctCount }}/{{ topic.totalQuestions }} correct | {{ topic.averageSecondsPerQuestion }}s avg
                    </p>
                  </div>
                } @empty {
                  <p class="text-sm text-zinc-400">No topic progress yet this week.</p>
                }
              </div>
            </section>

            <section class="panel p-4">
              <h2 class="text-lg font-black text-white">Weak-to-strong movement</h2>
              <div class="mt-4 space-y-3">
                @for (item of report()?.weakToStrongMovement || []; track item.topicName) {
                  <div class="rounded-lg bg-white/[0.04] p-3">
                    <div class="flex items-center justify-between gap-3">
                      <p class="font-bold text-white">{{ item.topicName }}</p>
                      <span class="rounded-md bg-white/10 px-2 py-1 text-xs font-bold text-zinc-200">{{ item.movement }}</span>
                    </div>
                    <p class="mt-2 text-sm text-zinc-400">
                      {{ item.previousAccuracyPercent }}% to {{ item.currentAccuracyPercent }}%
                    </p>
                  </div>
                } @empty {
                  <p class="text-sm text-zinc-400">Movement appears after two weeks of attempts.</p>
                }
              </div>
            </section>
          </div>
        }

        @if (error()) {
          <p class="mt-5 rounded-lg border border-red-500/30 bg-red-500/10 p-3 text-sm text-red-200">{{ error() }}</p>
        }
      </section>
    </main>
  `
})
export class WeeklyAnalysisPage implements OnInit {
  readonly report = signal<WeeklyReport | null>(null);
  readonly error = signal('');
  readonly activeDays = computed(() =>
    this.report()?.improvementGraph.filter((point) => point.questionsSolved > 0).length ?? 0
  );

  constructor(private readonly practiceApi: PracticeApiService) {}

  ngOnInit(): void {
    this.practiceApi.getCurrentWeeklyReport().subscribe({
      next: (response) => this.report.set(response.data),
      error: (err) => this.error.set(err.error?.error ?? 'Unable to load weekly analysis.')
    });
  }

  barHeight(accuracy: number): number {
    return Math.max(6, Math.min(100, accuracy));
  }

  shortDay(date: string): string {
    return new Date(date).toLocaleDateString(undefined, { weekday: 'short' });
  }

  formatTime(seconds: number): string {
    const hours = Math.floor(seconds / 3600);
    const mins = Math.floor((seconds % 3600) / 60);
    return hours > 0 ? `${hours}h ${mins}m` : `${mins}m`;
  }
}
