import { Component, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import {
  AdminMonitoring,
  AdminQuestion,
  AdminUser,
  AuditLog,
  Topic,
  UpsertQuestionRequest
} from '../../core/models/practice.models';
import { PracticeApiService } from '../../core/services/practice-api.service';
import { TopNavComponent } from '../../shared/top-nav.component';

type AdminTab = 'overview' | 'questions' | 'topics' | 'users' | 'audit';

@Component({
  selector: 'app-admin-dashboard-page',
  imports: [FormsModule, TopNavComponent],
  template: `
    <main class="page-shell">
      <app-top-nav />
      <section class="container-narrow py-5">
        <p class="eyebrow">Admin</p>
        <div class="grid gap-3 sm:grid-cols-[1fr_auto] sm:items-end">
          <div>
            <h1 class="mt-1 text-3xl font-black text-white">Platform control</h1>
            <p class="mt-2 text-sm text-zinc-400">Monitor ASPIRANT, manage content, and review admin activity.</p>
          </div>
          <span class="panel-soft px-3 py-2 text-sm font-bold text-[#6ff3dd]">Admin role required</span>
        </div>

        <div class="scroll-row mt-5">
          @for (item of tabs; track item.key) {
            <button class="btn btn-secondary" type="button" [class.btn-primary]="tab() === item.key" (click)="tab.set(item.key)">
              {{ item.label }}
            </button>
          }
        </div>

        @if (tab() === 'overview') {
          <div class="mt-5 grid gap-3 sm:grid-cols-2 lg:grid-cols-4">
            @for (metric of metrics(); track metric.label) {
              <article class="panel metric-card p-4">
                <p class="text-sm text-zinc-400">{{ metric.label }}</p>
                <p class="mt-2 text-2xl font-black text-white">{{ metric.value }}</p>
              </article>
            }
          </div>

          <section class="panel mt-5 p-4">
            <h2 class="text-lg font-black text-white">Topic popularity</h2>
            <div class="mt-4 grid gap-3">
              @for (topic of monitoring()?.topicPopularity || []; track topic.name) {
                <div class="grid grid-cols-[1fr_auto] items-center gap-3 rounded-lg bg-white/[0.04] p-3">
                  <span class="font-bold text-white">{{ topic.name }}</span>
                  <span class="text-sm font-black text-[#20d6b5]">{{ topic.count }}</span>
                </div>
              } @empty {
                <p class="text-sm text-zinc-400">No participation yet.</p>
              }
            </div>
          </section>
        }

        @if (tab() === 'questions') {
          <section class="panel mt-5 p-4">
            <h2 class="text-lg font-black text-white">Add question</h2>
            <div class="mt-4 grid gap-3 md:grid-cols-2">
              <select class="field" [(ngModel)]="questionForm.topicId" aria-label="Topic">
                @for (topic of topics(); track topic.id) {
                  <option [value]="topic.id">{{ topic.name }}</option>
                }
              </select>
              <select class="field" [(ngModel)]="questionForm.difficulty" aria-label="Difficulty">
                <option value="Easy">Easy</option>
                <option value="Medium">Medium</option>
                <option value="Hard">Hard</option>
              </select>
              <input class="field md:col-span-2" [(ngModel)]="questionForm.text" placeholder="English question" />
              <input class="field md:col-span-2" [(ngModel)]="questionForm.textHi" placeholder="Hindi question" />
              <input class="field" [(ngModel)]="questionForm.optionA" placeholder="Option A" />
              <input class="field" [(ngModel)]="questionForm.optionAHi" placeholder="Option A Hindi" />
              <input class="field" [(ngModel)]="questionForm.optionB" placeholder="Option B" />
              <input class="field" [(ngModel)]="questionForm.optionBHi" placeholder="Option B Hindi" />
              <input class="field" [(ngModel)]="questionForm.optionC" placeholder="Option C" />
              <input class="field" [(ngModel)]="questionForm.optionCHi" placeholder="Option C Hindi" />
              <input class="field" [(ngModel)]="questionForm.optionD" placeholder="Option D" />
              <input class="field" [(ngModel)]="questionForm.optionDHi" placeholder="Option D Hindi" />
              <select class="field" [(ngModel)]="questionForm.correctAnswer" aria-label="Correct answer">
                <option value="A">Correct A</option>
                <option value="B">Correct B</option>
                <option value="C">Correct C</option>
                <option value="D">Correct D</option>
              </select>
              <input class="field" [(ngModel)]="questionForm.tags" placeholder="Tags" />
              <input class="field md:col-span-2" [(ngModel)]="questionForm.explanation" placeholder="English explanation" />
              <input class="field md:col-span-2" [(ngModel)]="questionForm.explanationHi" placeholder="Hindi explanation" />
            </div>
            <button class="btn btn-primary mt-4" type="button" (click)="createQuestion()">Save question</button>
          </section>

          <section class="panel mt-5 p-4">
            <h2 class="text-lg font-black text-white">Questions</h2>
            <div class="mt-4 grid gap-3">
              @for (question of questions(); track question.id) {
                <article class="rounded-lg bg-white/[0.04] p-3">
                  <div class="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
                    <div>
                      <p class="font-bold text-white">{{ question.text }}</p>
                      <p class="mt-1 text-sm text-zinc-400">{{ question.topicName }} | {{ question.difficulty }}</p>
                    </div>
                    <button class="btn btn-secondary" type="button" (click)="deleteQuestion(question.id)">Delete</button>
                  </div>
                </article>
              } @empty {
                <p class="text-sm text-zinc-400">No questions found.</p>
              }
            </div>
          </section>
        }

        @if (tab() === 'topics') {
          <section class="panel mt-5 p-4">
            <h2 class="text-lg font-black text-white">Add topic</h2>
            <div class="mt-4 grid gap-3 sm:grid-cols-3">
              <input class="field" [(ngModel)]="topicForm.name" placeholder="Topic name" />
              <input class="field" [(ngModel)]="topicForm.slug" placeholder="Slug" />
              <input class="field" [(ngModel)]="topicForm.parentTopic" placeholder="Parent topic" />
            </div>
            <button class="btn btn-primary mt-4" type="button" (click)="createTopic()">Save topic</button>
          </section>

          <section class="panel mt-5 p-4">
            <h2 class="text-lg font-black text-white">Topics</h2>
            <div class="mt-4 grid gap-3 sm:grid-cols-2">
              @for (topic of topics(); track topic.id) {
                <article class="rounded-lg bg-white/[0.04] p-3">
                  <div class="flex items-start justify-between gap-3">
                    <div>
                      <p class="font-bold text-white">{{ topic.name }}</p>
                      <p class="mt-1 text-sm text-zinc-400">{{ topic.parentTopic || 'General' }} | {{ topic.questionCount }} questions</p>
                    </div>
                    <button class="btn btn-secondary" type="button" (click)="deleteTopic(topic.id)">Delete</button>
                  </div>
                </article>
              }
            </div>
          </section>
        }

        @if (tab() === 'users') {
          <section class="panel mt-5 p-4">
            <h2 class="text-lg font-black text-white">Users</h2>
            <div class="mt-4 grid gap-3">
              @for (user of users(); track user.id) {
                <article class="rounded-lg bg-white/[0.04] p-3">
                  <div class="grid gap-3 sm:grid-cols-[1fr_auto_auto] sm:items-center">
                    <div>
                      <p class="font-bold text-white">{{ user.displayName }} <span class="text-zinc-500">({{ user.userId }})</span></p>
                      <p class="mt-1 text-sm text-zinc-400">{{ user.role }} | Level {{ user.level }} | {{ user.xp }} XP</p>
                    </div>
                    <button class="btn btn-secondary" type="button" (click)="toggleRole(user)">
                      {{ user.role === 'Admin' ? 'Make student' : 'Make admin' }}
                    </button>
                    <button class="btn btn-secondary" type="button" (click)="toggleActive(user)">
                      {{ user.isActive ? 'Disable' : 'Enable' }}
                    </button>
                  </div>
                </article>
              }
            </div>
          </section>
        }

        @if (tab() === 'audit') {
          <section class="panel mt-5 p-4">
            <h2 class="text-lg font-black text-white">Audit logs</h2>
            <div class="mt-4 grid gap-3">
              @for (log of auditLogs(); track log.id) {
                <article class="rounded-lg bg-white/[0.04] p-3">
                  <p class="font-bold text-white">{{ log.action }} | {{ log.entityName }}</p>
                  <p class="mt-1 text-sm text-zinc-400">{{ log.details }}</p>
                </article>
              } @empty {
                <p class="text-sm text-zinc-400">No admin actions yet.</p>
              }
            </div>
          </section>
        }

        @if (error()) {
          <p class="mt-5 rounded-lg border border-red-500/30 bg-red-500/10 p-3 text-sm text-red-200">{{ error() }}</p>
        }
      </section>
    </main>
  `
})
export class AdminDashboardPage implements OnInit {
  readonly monitoring = signal<AdminMonitoring | null>(null);
  readonly questions = signal<AdminQuestion[]>([]);
  readonly topics = signal<Topic[]>([]);
  readonly users = signal<AdminUser[]>([]);
  readonly auditLogs = signal<AuditLog[]>([]);
  readonly tab = signal<AdminTab>('overview');
  readonly error = signal('');
  readonly tabs: { key: AdminTab; label: string }[] = [
    { key: 'overview', label: 'Overview' },
    { key: 'questions', label: 'Questions' },
    { key: 'topics', label: 'Topics' },
    { key: 'users', label: 'Users' },
    { key: 'audit', label: 'Audit' }
  ];
  readonly questionForm: UpsertQuestionRequest = this.emptyQuestion();
  readonly topicForm = { name: '', slug: '', parentTopic: '' };

  constructor(private readonly practiceApi: PracticeApiService) {}

  ngOnInit(): void {
    this.loadAll();
  }

  metrics(): { label: string; value: string }[] {
    const data = this.monitoring();
    return [
      { label: 'Registered users', value: `${data?.totalRegisteredUsers ?? 0}` },
      { label: 'Daily active', value: `${data?.dailyActiveUsers ?? 0}` },
      { label: 'Live students', value: `${data?.liveOnlineStudents ?? 0}` },
      { label: '7-day quizzes', value: `${data?.quizParticipationLast7Days ?? 0}` }
    ];
  }

  createQuestion(): void {
    this.practiceApi.createAdminQuestion(this.questionForm).subscribe({
      next: () => {
        Object.assign(this.questionForm, this.emptyQuestion(this.questionForm.topicId));
        this.loadQuestions();
      },
      error: (err) => this.showError(err, 'Unable to save question.')
    });
  }

  deleteQuestion(id: string): void {
    this.practiceApi.deleteAdminQuestion(id).subscribe({
      next: () => this.loadQuestions(),
      error: (err) => this.showError(err, 'Unable to delete question.')
    });
  }

  createTopic(): void {
    this.practiceApi.createAdminTopic(this.topicForm).subscribe({
      next: () => {
        this.topicForm.name = '';
        this.topicForm.slug = '';
        this.topicForm.parentTopic = '';
        this.loadTopics();
      },
      error: (err) => this.showError(err, 'Unable to save topic.')
    });
  }

  deleteTopic(id: string): void {
    this.practiceApi.deleteAdminTopic(id).subscribe({
      next: () => this.loadTopics(),
      error: (err) => this.showError(err, 'Unable to delete topic.')
    });
  }

  toggleRole(user: AdminUser): void {
    this.updateUser(user, { role: user.role === 'Admin' ? 'Student' : 'Admin' });
  }

  toggleActive(user: AdminUser): void {
    this.updateUser(user, { isActive: !user.isActive });
  }

  private updateUser(user: AdminUser, patch: Partial<{ role: 'Admin' | 'Student'; isActive: boolean }>): void {
    this.practiceApi
      .updateAdminUser(user.id, {
        displayName: user.displayName,
        role: patch.role ?? (user.role === 'Admin' ? 'Admin' : 'Student'),
        isActive: patch.isActive ?? user.isActive,
        dailyGoalQuestions: user.dailyGoalQuestions
      })
      .subscribe({
        next: () => this.loadUsers(),
        error: (err) => this.showError(err, 'Unable to update user.')
      });
  }

  private loadAll(): void {
    this.practiceApi.getAdminMonitoring().subscribe({
      next: (response) => this.monitoring.set(response.data),
      error: (err) => this.showError(err, 'Unable to load admin monitoring.')
    });
    this.loadTopics();
    this.loadQuestions();
    this.loadUsers();
    this.practiceApi.getAuditLogs().subscribe({
      next: (response) => this.auditLogs.set(response.data.items),
      error: (err) => this.showError(err, 'Unable to load audit logs.')
    });
  }

  private loadQuestions(): void {
    this.practiceApi.getAdminQuestions().subscribe({
      next: (response) => this.questions.set(response.data.items),
      error: (err) => this.showError(err, 'Unable to load questions.')
    });
  }

  private loadTopics(): void {
    this.practiceApi.getAdminTopics().subscribe({
      next: (response) => {
        this.topics.set(response.data.items);
        if (!this.questionForm.topicId && response.data.items[0]) {
          this.questionForm.topicId = response.data.items[0].id;
        }
      },
      error: (err) => this.showError(err, 'Unable to load topics.')
    });
  }

  private loadUsers(): void {
    this.practiceApi.getAdminUsers().subscribe({
      next: (response) => this.users.set(response.data.items),
      error: (err) => this.showError(err, 'Unable to load users.')
    });
  }

  private emptyQuestion(topicId = ''): UpsertQuestionRequest {
    return {
      topicId,
      text: '',
      textHi: '',
      optionA: '',
      optionAHi: '',
      optionB: '',
      optionBHi: '',
      optionC: '',
      optionCHi: '',
      optionD: '',
      optionDHi: '',
      correctAnswer: 'A',
      explanation: '',
      explanationHi: '',
      difficulty: 'Easy',
      tags: ''
    };
  }

  private showError(err: { error?: { error?: string } }, fallback: string): void {
    this.error.set(err.error?.error ?? fallback);
  }
}
