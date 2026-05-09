import { Component, OnDestroy, OnInit, computed, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import {
  PreparationAnswerFeedback,
  PreparationQuestion,
  PreparationSession,
  PreparationSessionResult
} from '../../core/models/practice.models';
import { PracticeApiService } from '../../core/services/practice-api.service';
import { TopNavComponent } from '../../shared/top-nav.component';

@Component({
  selector: 'app-preparation-mode-page',
  imports: [RouterLink, TopNavComponent],
  template: `
    <main class="page-shell">
      <app-top-nav />

      <section class="container-narrow py-5">
        @if (loading()) {
          <p class="text-sm text-zinc-400">Loading practice session...</p>
        } @else if (session() && currentQuestion()) {
          <div class="mb-4 flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
            <div>
              <a routerLink="/topics" class="text-sm font-bold text-[#20d6b5]">Exit practice</a>
              <h1 class="mt-2 text-2xl font-black text-white">{{ session()?.topicName }}</h1>
            </div>
            <div class="flex items-center gap-2 text-sm">
              <span class="rounded-md bg-white/10 px-3 py-2 font-bold text-white">{{ formatTime(elapsedSeconds()) }}</span>
              <span class="rounded-md bg-[#20d6b5]/15 px-3 py-2 font-bold text-[#6ff3dd]">
                {{ session()?.correctCount || correctCount() }}/{{ answeredCount() }}
              </span>
            </div>
          </div>

          <div class="h-2 overflow-hidden rounded-full bg-white/10">
            <div class="h-full bg-[#20d6b5]" [style.width.%]="progressPercent()"></div>
          </div>

          <div class="mt-4 grid gap-4 lg:grid-cols-[1fr_280px]">
            <section class="panel p-4">
              <div class="flex items-center justify-between gap-3">
                <p class="text-sm font-bold text-zinc-400">
                  Question {{ currentIndex() + 1 }} of {{ questionCount() }}
                </p>
                <span class="rounded-md bg-white/10 px-2 py-1 text-xs text-zinc-300">
                  {{ currentQuestion()?.difficulty }}
                </span>
              </div>

              <h2 class="mt-4 text-xl font-black leading-8 text-white">{{ currentQuestion()?.text }}</h2>

              <div class="mt-5 grid gap-3">
                @for (option of currentQuestion()?.options || []; track option.key) {
                  <button
                    type="button"
                    class="min-h-[52px] rounded-lg border px-4 text-left text-sm font-bold transition"
                    [class.border-[#20d6b5]]="isCorrectOption(option.key)"
                    [class.bg-[#20d6b5]]="isCorrectOption(option.key)"
                    [class.text-[#06100e]]="isCorrectOption(option.key)"
                    [class.border-red-400]="isWrongSelectedOption(option.key)"
                    [class.bg-red-500]="isWrongSelectedOption(option.key)"
                    [class.text-white]="isWrongSelectedOption(option.key) || !isCorrectOption(option.key)"
                    [class.border-white/10]="!isCorrectOption(option.key) && !isWrongSelectedOption(option.key)"
                    [class.bg-white/[0.04]]="!isCorrectOption(option.key) && !isWrongSelectedOption(option.key)"
                    [disabled]="Boolean(feedback()) || submittingAnswer()"
                    (click)="submitAnswer(option.key)"
                  >
                    {{ option.key }}. {{ option.text }}
                  </button>
                }
              </div>

              @if (feedback()) {
                <div
                  class="mt-5 rounded-lg border p-4"
                  [class.border-[#20d6b5]/40]="feedback()?.isCorrect"
                  [class.bg-[#20d6b5]/10]="feedback()?.isCorrect"
                  [class.border-red-500/30]="!feedback()?.isCorrect"
                  [class.bg-red-500/10]="!feedback()?.isCorrect"
                >
                  <p class="font-black" [class.text-[#6ff3dd]]="feedback()?.isCorrect" [class.text-red-200]="!feedback()?.isCorrect">
                    {{ feedback()?.isCorrect ? 'Correct' : 'Wrong' }}
                  </p>
                  <p class="mt-2 text-sm leading-6 text-zinc-200">{{ feedback()?.explanation }}</p>
                </div>
              }

              <div class="mobile-action-bar mt-5 grid grid-cols-2 gap-3">
                <button class="btn btn-secondary" type="button" [disabled]="currentIndex() === 0" (click)="previous()">
                  Previous
                </button>
                @if (isLastQuestion()) {
                  <button class="btn btn-primary" type="button" [disabled]="!feedback() || submittingSession()" (click)="submitSession()">
                    {{ submittingSession() ? 'Submitting...' : 'Finish' }}
                  </button>
                } @else {
                  <button class="btn btn-primary" type="button" [disabled]="!feedback()" (click)="next()">
                    Next
                  </button>
                }
              </div>
            </section>

            <aside class="panel p-4">
              <h2 class="text-lg font-black text-white">Progress</h2>
              <div class="mt-4 grid grid-cols-5 gap-2 lg:grid-cols-4">
                @for (question of session()?.questions || []; track question.id; let index = $index) {
                  <button
                    type="button"
                    class="grid aspect-square place-items-center rounded-md border text-sm font-black"
                    [class.border-[#20d6b5]]="index === currentIndex()"
                    [class.bg-[#20d6b5]]="question.isCorrect === true"
                    [class.text-[#06100e]]="question.isCorrect === true"
                    [class.bg-red-500]="question.isCorrect === false"
                    [class.text-white]="question.isCorrect !== true"
                    [class.border-white/10]="index !== currentIndex()"
                    (click)="goTo(index)"
                  >
                    {{ index + 1 }}
                  </button>
                }
              </div>
            </aside>
          </div>
        }

        @if (result()) {
          <div class="panel mt-5 p-5">
            <h2 class="text-2xl font-black text-white">Session complete</h2>
            <div class="mt-4 grid gap-3 sm:grid-cols-4">
              <div class="rounded-lg bg-white/[0.04] p-3">
                <p class="text-sm text-zinc-400">Score</p>
                <p class="mt-1 text-2xl font-black text-white">{{ result()?.correctCount }}/{{ result()?.totalQuestions }}</p>
              </div>
              <div class="rounded-lg bg-white/[0.04] p-3">
                <p class="text-sm text-zinc-400">Accuracy</p>
                <p class="mt-1 text-2xl font-black text-white">{{ result()?.accuracyPercent }}%</p>
              </div>
              <div class="rounded-lg bg-white/[0.04] p-3">
                <p class="text-sm text-zinc-400">Time</p>
                <p class="mt-1 text-2xl font-black text-white">{{ formatTime(result()?.totalSeconds || 0) }}</p>
              </div>
              <div class="rounded-lg bg-white/[0.04] p-3">
                <p class="text-sm text-zinc-400">Avg speed</p>
                <p class="mt-1 text-2xl font-black text-white">{{ result()?.averageSecondsPerQuestion }}s</p>
              </div>
            </div>
            <a [routerLink]="['/analysis', result()?.sessionId]" class="btn btn-secondary mt-3 inline-grid place-items-center">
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
export class PreparationModePage implements OnInit, OnDestroy {
  readonly session = signal<PreparationSession | null>(null);
  readonly currentIndex = signal(0);
  readonly feedback = signal<PreparationAnswerFeedback | null>(null);
  readonly result = signal<PreparationSessionResult | null>(null);
  readonly elapsedSeconds = signal(0);
  readonly questionStartedAt = signal(Date.now());
  readonly loading = signal(true);
  readonly submittingAnswer = signal(false);
  readonly submittingSession = signal(false);
  readonly error = signal('');
  readonly questionCount = computed(() => this.session()?.questions.length ?? 0);
  readonly currentQuestion = computed(() => this.session()?.questions[this.currentIndex()] ?? null);
  readonly answeredCount = computed(() =>
    this.session()?.questions.filter((question) => question.selectedAnswer != null).length ?? 0
  );
  readonly correctCount = computed(() =>
    this.session()?.questions.filter((question) => question.isCorrect === true).length ?? 0
  );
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

    this.practiceApi.getPreparationSession(sessionId).subscribe({
      next: (response) => {
        this.session.set(response.data);
        this.elapsedSeconds.set(response.data.totalSeconds || 0);
        this.loading.set(false);
        this.startTimer();
      },
      error: (err) => {
        this.error.set(err.error?.error ?? 'Unable to load session.');
        this.loading.set(false);
      }
    });
  }

  ngOnDestroy(): void {
    if (this.timerId) {
      clearInterval(this.timerId);
    }
  }

  submitAnswer(optionKey: string): void {
    const session = this.session();
    const question = this.currentQuestion();
    if (!session || !question || this.feedback()) {
      return;
    }

    this.submittingAnswer.set(true);
    this.error.set('');
    const timeSpentSeconds = Math.max(1, Math.round((Date.now() - this.questionStartedAt()) / 1000));

    this.practiceApi
      .submitPreparationAnswer(session.id, {
        questionId: question.questionId,
        selectedAnswer: optionKey,
        timeSpentSeconds
      })
      .subscribe({
        next: (response) => {
          this.feedback.set(response.data);
          this.patchCurrentQuestion(response.data, timeSpentSeconds);
          this.submittingAnswer.set(false);
        },
        error: (err) => {
          this.error.set(err.error?.error ?? 'Unable to submit answer.');
          this.submittingAnswer.set(false);
        }
      });
  }

  previous(): void {
    if (this.currentIndex() === 0) {
      return;
    }

    this.goTo(this.currentIndex() - 1);
  }

  next(): void {
    if (!this.isLastQuestion()) {
      this.goTo(this.currentIndex() + 1);
    }
  }

  goTo(index: number): void {
    this.currentIndex.set(index);
    this.feedback.set(null);
    this.questionStartedAt.set(Date.now());
  }

  isLastQuestion(): boolean {
    return this.currentIndex() === this.questionCount() - 1;
  }

  isCorrectOption(optionKey: string): boolean {
    return this.normalizeAnswer(this.feedback()?.correctAnswer) === optionKey;
  }

  isWrongSelectedOption(optionKey: string): boolean {
    const selected = this.normalizeAnswer(this.feedback()?.selectedAnswer);
    return Boolean(this.feedback()) && selected === optionKey && !this.feedback()?.isCorrect;
  }

  submitSession(): void {
    const session = this.session();
    if (!session) {
      return;
    }

    this.submittingSession.set(true);
    this.practiceApi.submitPreparationSession(session.id, this.elapsedSeconds()).subscribe({
      next: (response) => {
        this.result.set(response.data);
        this.submittingSession.set(false);
        if (this.timerId) {
          clearInterval(this.timerId);
        }
      },
      error: (err) => {
        this.error.set(err.error?.error ?? 'Unable to finish session.');
        this.submittingSession.set(false);
      }
    });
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

  Boolean(value: unknown): boolean {
    return Boolean(value);
  }

  private startTimer(): void {
    this.timerId = setInterval(() => this.elapsedSeconds.update((value) => value + 1), 1000);
  }

  private patchCurrentQuestion(feedback: PreparationAnswerFeedback, timeSpentSeconds: number): void {
    const session = this.session();
    if (!session) {
      return;
    }

    const questions = session.questions.map((question): PreparationQuestion => {
      if (question.questionId !== feedback.questionId) {
        return question;
      }

      return {
        ...question,
        selectedAnswer: feedback.selectedAnswer,
        isCorrect: feedback.isCorrect,
        timeSpentSeconds
      };
    });

    this.session.set({
      ...session,
      answeredCount: feedback.answeredCount,
      correctCount: feedback.correctCount,
      questions
    });
  }

  private normalizeAnswer(answer: string | number | null | undefined): string | null {
    if (answer == null) {
      return null;
    }

    if (typeof answer === 'number') {
      return ['A', 'B', 'C', 'D'][answer - 1] ?? null;
    }

    return answer;
  }
}
