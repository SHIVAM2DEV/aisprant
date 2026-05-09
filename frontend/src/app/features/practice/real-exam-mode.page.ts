import { Component, OnDestroy, OnInit, computed, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import {
  RealExamQuestion,
  RealExamSession,
  RealExamSessionResult
} from '../../core/models/practice.models';
import { PracticeApiService } from '../../core/services/practice-api.service';
import { TopNavComponent } from '../../shared/top-nav.component';

@Component({
  selector: 'app-real-exam-mode-page',
  imports: [RouterLink, TopNavComponent],
  template: `
    <main class="page-shell">
      <app-top-nav />

      <section class="container-narrow py-5">
        @if (loading()) {
          <p class="text-sm text-zinc-400">Loading exam...</p>
        } @else if (session() && currentQuestion() && !result()) {
          <div class="mb-4 flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
            <div>
              <a routerLink="/topics" class="text-sm font-bold text-[#20d6b5]">Exit exam</a>
              <h1 class="mt-2 text-2xl font-black text-white">{{ session()?.topicName }} Exam</h1>
            </div>
            <div class="flex flex-wrap items-center gap-2 text-sm">
              <span class="rounded-md bg-white/10 px-3 py-2 font-bold text-white">{{ formatTime(elapsedSeconds()) }}</span>
              <span class="rounded-md bg-[#20d6b5]/15 px-3 py-2 font-bold text-[#6ff3dd]">{{ answeredCount() }} answered</span>
              <span class="rounded-md bg-amber-400/15 px-3 py-2 font-bold text-amber-200">{{ markedCount() }} review</span>
            </div>
          </div>

          <div class="h-2 overflow-hidden rounded-full bg-white/10">
            <div class="h-full bg-[#20d6b5]" [style.width.%]="progressPercent()"></div>
          </div>

          <div class="mt-4 grid gap-4 lg:grid-cols-[1fr_300px]">
            <section class="panel p-4">
              <div class="flex items-center justify-between gap-3">
                <p class="text-sm font-bold text-zinc-400">Question {{ currentIndex() + 1 }} of {{ questionCount() }}</p>
                <span class="rounded-md bg-white/10 px-2 py-1 text-xs text-zinc-300">{{ currentQuestion()?.difficulty }}</span>
              </div>

              <h2 class="mt-4 text-xl font-black leading-8 text-white">{{ currentQuestion()?.text }}</h2>

              <div class="mt-5 grid gap-3">
                @for (option of currentQuestion()?.options || []; track option.key) {
                  <button
                    type="button"
                    class="min-h-[52px] rounded-lg border px-4 text-left text-sm font-bold transition"
                    [class.border-[#20d6b5]]="normalizeAnswer(currentQuestion()?.selectedAnswer) === option.key"
                    [class.bg-[#20d6b5]/15]="normalizeAnswer(currentQuestion()?.selectedAnswer) === option.key"
                    [class.text-[#6ff3dd]]="normalizeAnswer(currentQuestion()?.selectedAnswer) === option.key"
                    [class.border-white/10]="normalizeAnswer(currentQuestion()?.selectedAnswer) !== option.key"
                    [class.bg-white/[0.04]]="normalizeAnswer(currentQuestion()?.selectedAnswer) !== option.key"
                    [class.text-white]="normalizeAnswer(currentQuestion()?.selectedAnswer) !== option.key"
                    [disabled]="saving()"
                    (click)="selectAnswer(option.key)"
                  >
                    {{ option.key }}. {{ option.text }}
                  </button>
                }
              </div>

              <div class="mobile-action-bar mt-5 grid gap-3 sm:grid-cols-4">
                <button class="btn btn-secondary" type="button" [disabled]="currentIndex() === 0" (click)="previous()">Previous</button>
                <button class="btn btn-secondary" type="button" (click)="clearAnswer()">Skip</button>
                <button class="btn btn-secondary" type="button" (click)="toggleReview()">
                  {{ currentQuestion()?.isMarkedForReview ? 'Unmark' : 'Review' }}
                </button>
                @if (isLastQuestion()) {
                  <button class="btn btn-primary" type="button" [disabled]="submitting()" (click)="submitExam()">
                    {{ submitting() ? 'Submitting...' : 'Submit' }}
                  </button>
                } @else {
                  <button class="btn btn-primary" type="button" (click)="next()">Next</button>
                }
              </div>
            </section>

            <aside class="panel p-4">
              <h2 class="text-lg font-black text-white">Navigation</h2>
              <div class="mt-4 grid grid-cols-5 gap-2 lg:grid-cols-4">
                @for (question of session()?.questions || []; track question.id; let index = $index) {
                  <button
                    type="button"
                    class="grid aspect-square place-items-center rounded-md border text-sm font-black"
                    [class.border-[#20d6b5]]="index === currentIndex()"
                    [class.bg-amber-400]="question.isMarkedForReview"
                    [class.text-[#161000]]="question.isMarkedForReview"
                    [class.bg-[#20d6b5]]="!question.isMarkedForReview && question.selectedAnswer != null"
                    [class.text-[#06100e]]="!question.isMarkedForReview && question.selectedAnswer != null"
                    [class.bg-white/[0.04]]="!question.isMarkedForReview && question.selectedAnswer == null"
                    [class.text-white]="!question.isMarkedForReview && question.selectedAnswer == null"
                    [class.border-white/10]="index !== currentIndex()"
                    (click)="goTo(index)"
                  >
                    {{ index + 1 }}
                  </button>
                }
              </div>

              <div class="mt-5 space-y-2 text-sm text-zinc-300">
                <p><span class="font-black text-[#6ff3dd]">{{ answeredCount() }}</span> answered</p>
                <p><span class="font-black text-amber-200">{{ markedCount() }}</span> marked</p>
                <p><span class="font-black text-white">{{ skippedCount() }}</span> skipped</p>
              </div>
            </aside>
          </div>
        }

        @if (result()) {
          <div class="panel p-5">
            <p class="text-sm font-bold text-[#20d6b5]">Real Exam Result</p>
            <h1 class="mt-2 text-3xl font-black text-white">Submitted</h1>
            <div class="mt-5 grid gap-3 sm:grid-cols-2 lg:grid-cols-4">
              <div class="rounded-lg bg-white/[0.04] p-3">
                <p class="text-sm text-zinc-400">Score</p>
                <p class="mt-1 text-2xl font-black text-white">{{ result()?.correctCount }}/{{ result()?.totalQuestions }}</p>
              </div>
              <div class="rounded-lg bg-white/[0.04] p-3">
                <p class="text-sm text-zinc-400">Accuracy</p>
                <p class="mt-1 text-2xl font-black text-white">{{ result()?.accuracyPercent }}%</p>
              </div>
              <div class="rounded-lg bg-white/[0.04] p-3">
                <p class="text-sm text-zinc-400">Wrong</p>
                <p class="mt-1 text-2xl font-black text-white">{{ result()?.wrongCount }}</p>
              </div>
              <div class="rounded-lg bg-white/[0.04] p-3">
                <p class="text-sm text-zinc-400">Skipped</p>
                <p class="mt-1 text-2xl font-black text-white">{{ result()?.skippedCount }}</p>
              </div>
              <div class="rounded-lg bg-white/[0.04] p-3">
                <p class="text-sm text-zinc-400">Time</p>
                <p class="mt-1 text-2xl font-black text-white">{{ formatTime(result()?.totalSeconds || 0) }}</p>
              </div>
              <div class="rounded-lg bg-white/[0.04] p-3">
                <p class="text-sm text-zinc-400">Avg speed</p>
                <p class="mt-1 text-2xl font-black text-white">{{ result()?.averageSecondsPerQuestion }}s</p>
              </div>
              <div class="rounded-lg bg-white/[0.04] p-3">
                <p class="text-sm text-zinc-400">Marked</p>
                <p class="mt-1 text-2xl font-black text-white">{{ result()?.markedForReviewCount }}</p>
              </div>
              <div class="rounded-lg bg-white/[0.04] p-3">
                <p class="text-sm text-zinc-400">Answered</p>
                <p class="mt-1 text-2xl font-black text-white">{{ result()?.answeredCount }}</p>
              </div>
            </div>
            <a routerLink="/topics" class="btn btn-primary mt-5 inline-grid place-items-center">Practice another topic</a>
            <a [routerLink]="['/analysis', result()?.sessionId]" class="btn btn-secondary ml-3 mt-5 inline-grid place-items-center">
              View analysis
            </a>
          </div>
        }

        @if (error()) {
          <p class="mt-5 rounded-lg border border-red-500/30 bg-red-500/10 p-3 text-sm text-red-200">{{ error() }}</p>
        }
      </section>
    </main>
  `
})
export class RealExamModePage implements OnInit, OnDestroy {
  readonly session = signal<RealExamSession | null>(null);
  readonly currentIndex = signal(0);
  readonly result = signal<RealExamSessionResult | null>(null);
  readonly elapsedSeconds = signal(0);
  readonly questionStartedAt = signal(Date.now());
  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly submitting = signal(false);
  readonly error = signal('');
  readonly questionCount = computed(() => this.session()?.questions.length ?? 0);
  readonly currentQuestion = computed(() => this.session()?.questions[this.currentIndex()] ?? null);
  readonly answeredCount = computed(() =>
    this.session()?.questions.filter((question) => question.selectedAnswer != null).length ?? 0
  );
  readonly markedCount = computed(() =>
    this.session()?.questions.filter((question) => question.isMarkedForReview).length ?? 0
  );
  readonly skippedCount = computed(() => this.questionCount() - this.answeredCount());
  readonly progressPercent = computed(() =>
    this.questionCount() === 0 ? 0 : ((this.currentIndex() + 1) / this.questionCount()) * 100
  );
  private timerId: ReturnType<typeof setInterval> | null = null;

  constructor(
    private readonly route: ActivatedRoute,
    private readonly practiceApi: PracticeApiService
  ) {}

  ngOnInit(): void {
    const sessionId = this.route.snapshot.paramMap.get('sessionId');
    if (!sessionId) {
      this.error.set('Session is missing.');
      this.loading.set(false);
      return;
    }

    this.practiceApi.getRealExamSession(sessionId).subscribe({
      next: (response) => {
        this.session.set(response.data);
        this.elapsedSeconds.set(response.data.totalSeconds || 0);
        this.loading.set(false);
        this.startTimer();
      },
      error: (err) => {
        this.error.set(err.error?.error ?? 'Unable to load exam.');
        this.loading.set(false);
      }
    });
  }

  ngOnDestroy(): void {
    if (this.timerId) {
      clearInterval(this.timerId);
    }
  }

  selectAnswer(optionKey: string): void {
    this.saveAnswer(optionKey);
  }

  clearAnswer(): void {
    this.saveAnswer(null);
  }

  toggleReview(): void {
    const session = this.session();
    const question = this.currentQuestion();
    if (!session || !question) {
      return;
    }

    this.practiceApi
      .markRealExamQuestion(session.id, question.questionId, !question.isMarkedForReview)
      .subscribe({
        next: (response) => this.session.set(response.data),
        error: (err) => this.error.set(err.error?.error ?? 'Unable to update review mark.')
      });
  }

  previous(): void {
    if (this.currentIndex() > 0) {
      this.goTo(this.currentIndex() - 1);
    }
  }

  next(): void {
    if (!this.isLastQuestion()) {
      this.goTo(this.currentIndex() + 1);
    }
  }

  goTo(index: number): void {
    this.currentIndex.set(index);
    this.questionStartedAt.set(Date.now());
  }

  isLastQuestion(): boolean {
    return this.currentIndex() === this.questionCount() - 1;
  }

  submitExam(): void {
    const session = this.session();
    if (!session) {
      return;
    }

    this.submitting.set(true);
    this.practiceApi.submitRealExamSession(session.id, this.elapsedSeconds()).subscribe({
      next: (response) => {
        this.result.set(response.data);
        this.submitting.set(false);
        if (this.timerId) {
          clearInterval(this.timerId);
        }
      },
      error: (err) => {
        this.error.set(err.error?.error ?? 'Unable to submit exam.');
        this.submitting.set(false);
      }
    });
  }

  normalizeAnswer(answer: string | number | null | undefined): string | null {
    if (answer == null) {
      return null;
    }

    if (typeof answer === 'number') {
      return ['A', 'B', 'C', 'D'][answer - 1] ?? null;
    }

    return answer;
  }

  formatTime(seconds: number): string {
    const mins = Math.floor(seconds / 60)
      .toString()
      .padStart(2, '0');
    const secs = Math.floor(seconds % 60)
      .toString()
      .padStart(2, '0');
    return `${mins}:${secs}`;
  }

  private saveAnswer(selectedAnswer: string | null): void {
    const session = this.session();
    const question = this.currentQuestion();
    if (!session || !question) {
      return;
    }

    this.saving.set(true);
    const timeSpentSeconds = Math.max(1, Math.round((Date.now() - this.questionStartedAt()) / 1000));
    this.practiceApi
      .saveRealExamAnswer(session.id, {
        questionId: question.questionId,
        selectedAnswer,
        timeSpentSeconds
      })
      .subscribe({
        next: (response) => {
          this.session.set(response.data);
          this.questionStartedAt.set(Date.now());
          this.saving.set(false);
        },
        error: (err) => {
          this.error.set(err.error?.error ?? 'Unable to save answer.');
          this.saving.set(false);
        }
      });
  }

  private startTimer(): void {
    this.timerId = setInterval(() => this.elapsedSeconds.update((value) => value + 1), 1000);
  }
}
