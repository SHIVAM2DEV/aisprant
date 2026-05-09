import { Component, OnInit, computed, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { QuestionPractice, Topic } from '../../core/models/practice.models';
import { PracticeApiService } from '../../core/services/practice-api.service';
import { TopNavComponent } from '../../shared/top-nav.component';

@Component({
  selector: 'app-practice-setup-page',
  imports: [FormsModule, RouterLink, TopNavComponent],
  template: `
    <main class="page-shell">
      <app-top-nav />
      <section class="container-narrow py-5">
        <a routerLink="/topics" class="text-sm font-bold text-[#20d6b5]">Back to topics</a>

        @if (loading()) {
          <div class="mt-5 grid gap-4 lg:grid-cols-[0.9fr_1.1fr]">
            <section class="panel p-4">
              <div class="skeleton h-4 w-28 rounded"></div>
              <div class="skeleton mt-3 h-8 w-48 rounded"></div>
              <div class="skeleton mt-5 h-12 w-full rounded"></div>
              <div class="mt-6 grid grid-cols-3 gap-2">
                @for (item of [1, 2, 3]; track item) {
                  <div class="skeleton h-12 rounded-lg"></div>
                }
              </div>
            </section>
            <section class="panel p-4">
              <div class="skeleton h-6 w-40 rounded"></div>
              @for (item of [1, 2, 3]; track item) {
                <div class="skeleton mt-4 h-24 rounded-lg"></div>
              }
            </section>
          </div>
        } @else if (topic()) {
          <div class="mt-5 grid gap-4 lg:grid-cols-[0.9fr_1.1fr]">
            <section class="panel p-4">
              <p class="eyebrow">{{ topic()?.parentTopic || 'Practice' }}</p>
              <h1 class="mt-2 text-3xl font-black text-white">{{ topic()?.name }}</h1>
              <p class="mt-3 text-sm leading-6 text-zinc-300">Choose question count and start instantly.</p>

              <div class="mt-6 grid grid-cols-3 gap-2">
                @for (count of presetCounts; track count) {
                  <button
                    type="button"
                    class="btn"
                    [class.btn-primary]="selectedCount() === count"
                    [class.btn-secondary]="selectedCount() !== count"
                    (click)="selectCount(count)"
                  >
                    {{ count }}
                  </button>
                }
              </div>

              <label class="mt-4 block text-sm font-bold text-zinc-300">Custom count</label>
              <input
                class="field mt-2"
                type="number"
                min="1"
                max="100"
                [ngModel]="customCount()"
                (ngModelChange)="selectCustomCount($event)"
              />

              <div class="mt-6 grid gap-3 sm:grid-cols-2">
                <button class="btn btn-primary" type="button" [disabled]="starting()" (click)="startPreparationMode()">
                  {{ starting() ? 'Starting...' : 'Preparation mode' }}
                </button>
                <button class="btn btn-secondary" type="button" [disabled]="startingExam()" (click)="startRealExamMode()">
                  {{ startingExam() ? 'Starting...' : 'Real exam mode' }}
                </button>
              </div>

              <p class="mt-4 text-sm text-zinc-500">
                Selected: {{ selectedCount() }} questions. Available now: {{ topic()?.questionCount }}.
              </p>
            </section>

            <section class="panel p-4">
              <div class="flex items-center justify-between">
                <h2 class="text-lg font-black text-white">Question preview</h2>
                <span class="text-sm text-zinc-400">{{ questions().length }} loaded</span>
              </div>

              <div class="mt-4 space-y-3">
                @for (question of previewQuestions(); track question.id) {
                  <article class="rounded-lg border border-white/10 bg-white/[0.04] p-3">
                    <div class="flex items-center justify-between gap-3">
                      <p class="text-sm font-bold text-white">{{ question.text }}</p>
                      <span class="shrink-0 rounded-md bg-white/10 px-2 py-1 text-xs text-zinc-300">
                        {{ question.difficulty }}
                      </span>
                    </div>
                    <div class="mt-3 grid gap-2">
                      @for (option of question.options; track option.key) {
                        <p class="rounded-md bg-black/20 px-3 py-2 text-sm text-zinc-300">
                          {{ option.key }}. {{ option.text }}
                        </p>
                      }
                    </div>
                  </article>
                } @empty {
                  <p class="text-sm text-zinc-400">No questions available for this topic yet.</p>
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
export class PracticeSetupPage implements OnInit {
  readonly presetCounts = [20, 50, 100];
  readonly topic = signal<Topic | null>(null);
  readonly questions = signal<QuestionPractice[]>([]);
  readonly selectedCount = signal(20);
  readonly customCount = signal(20);
  readonly loading = signal(true);
  readonly starting = signal(false);
  readonly startingExam = signal(false);
  readonly error = signal('');
  readonly previewQuestions = computed(() => this.questions().slice(0, 5));

  constructor(
    private readonly route: ActivatedRoute,
    private readonly practiceApi: PracticeApiService,
    private readonly router: Router
  ) {}

  ngOnInit(): void {
    const topicId = this.route.snapshot.paramMap.get('topicId');
    if (!topicId) {
      this.error.set('Topic is missing.');
      this.loading.set(false);
      return;
    }

    forkJoin({
      topic: this.practiceApi.getTopic(topicId),
      questions: this.practiceApi.getPracticeSet(topicId, this.selectedCount())
    }).subscribe({
      next: ({ topic, questions }) => {
        this.topic.set(topic.data);
        this.questions.set(questions.data);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(err.error?.error ?? 'Unable to prepare this topic.');
        this.loading.set(false);
      }
    });
  }

  selectCount(count: number): void {
    this.selectedCount.set(count);
    this.customCount.set(count);
    this.reloadQuestions();
  }

  selectCustomCount(value: number | string): void {
    const count = Math.max(1, Math.min(100, Number(value) || 1));
    this.customCount.set(count);
    this.selectedCount.set(count);
    this.reloadQuestions();
  }

  private reloadQuestions(): void {
    const topicId = this.topic()?.id;
    if (!topicId) {
      return;
    }

    this.practiceApi.getPracticeSet(topicId, this.selectedCount()).subscribe({
      next: (response) => this.questions.set(response.data),
      error: (err) => this.error.set(err.error?.error ?? 'Unable to load questions.')
    });
  }

  startPreparationMode(): void {
    const topicId = this.topic()?.id;
    if (!topicId) {
      return;
    }

    this.starting.set(true);
    this.error.set('');
    this.practiceApi
      .startPreparationSession({ topicId, count: this.selectedCount() })
      .subscribe({
        next: (response) => this.router.navigate(['/practice/preparation', response.data.id]),
        error: (err) => {
          this.error.set(err.error?.error ?? 'Unable to start preparation mode.');
          this.starting.set(false);
        }
      });
  }

  startRealExamMode(): void {
    const topicId = this.topic()?.id;
    if (!topicId) {
      return;
    }

    this.startingExam.set(true);
    this.error.set('');
    this.practiceApi
      .startRealExamSession({ topicId, count: this.selectedCount() })
      .subscribe({
        next: (response) => this.router.navigate(['/practice/exam', response.data.id]),
        error: (err) => {
          this.error.set(err.error?.error ?? 'Unable to start real exam mode.');
          this.startingExam.set(false);
        }
      });
  }
}
