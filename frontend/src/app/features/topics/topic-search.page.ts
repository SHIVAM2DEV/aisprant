import { Component, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { debounceTime, distinctUntilChanged, Subject, switchMap } from 'rxjs';
import { PracticeApiService } from '../../core/services/practice-api.service';
import { TopNavComponent } from '../../shared/top-nav.component';

@Component({
  selector: 'app-topic-search-page',
  imports: [FormsModule, RouterLink, TopNavComponent],
  template: `
    <main class="page-shell">
      <app-top-nav />
      <section class="container-narrow py-5">
        <div class="flex flex-col gap-2 sm:flex-row sm:items-end sm:justify-between">
          <div>
            <p class="eyebrow">Practice library</p>
            <h1 class="text-3xl font-black text-white">Search topics</h1>
            <p class="mt-2 text-sm text-zinc-400">Pick a topic and launch preparation or exam mode.</p>
          </div>
          <span class="text-sm text-zinc-400">{{ totalCount() }} topics</span>
        </div>

        <input
          class="field mt-5"
          [ngModel]="query()"
          (ngModelChange)="onQueryChange($event)"
          placeholder="Percentage, Polity, Reasoning..."
          inputmode="search"
        />

        @if (loading()) {
          <div class="mt-5 grid gap-3 sm:grid-cols-2 lg:grid-cols-3">
            @for (item of [1, 2, 3]; track item) {
              <div class="panel p-4">
                <div class="skeleton h-5 w-32 rounded"></div>
                <div class="skeleton mt-3 h-4 w-24 rounded"></div>
                <div class="skeleton mt-5 h-4 w-full rounded"></div>
              </div>
            }
          </div>
        }

        @if (error()) {
          <p class="mt-5 rounded-lg border border-red-500/30 bg-red-500/10 p-3 text-sm text-red-200">{{ error() }}</p>
        }

        <div class="mt-5 grid gap-3 sm:grid-cols-2 lg:grid-cols-3" [class.hidden]="loading()">
          @for (topic of topics(); track topic.id) {
            <a
              [routerLink]="['/practice/setup', topic.id]"
              class="panel block p-4 text-left transition hover:-translate-y-0.5 hover:border-[#20d6b5]/60"
            >
              <p class="font-black text-white">{{ topic.name }}</p>
              <p class="mt-2 text-sm text-zinc-400">{{ topic.parentTopic || 'General' }}</p>
              <div class="mt-4 flex items-center justify-between">
                <span class="text-sm text-zinc-500">{{ topic.questionCount }} questions</span>
                <span class="text-sm font-black text-[#20d6b5]">Practice</span>
              </div>
            </a>
          } @empty {
            @if (!loading()) {
              <div class="panel p-4 text-sm text-zinc-300">No topics found.</div>
            }
          }
        </div>
      </section>
    </main>
  `
})
export class TopicSearchPage implements OnInit {
  readonly query = signal('');
  readonly topics = signal<import('../../core/models/practice.models').Topic[]>([]);
  readonly totalCount = signal(0);
  readonly loading = signal(false);
  readonly error = signal('');
  private readonly queryChanges = new Subject<string>();

  constructor(private readonly practiceApi: PracticeApiService) {}

  ngOnInit(): void {
    this.queryChanges
      .pipe(
        debounceTime(180),
        distinctUntilChanged(),
        switchMap((query) => {
          this.loading.set(true);
          this.error.set('');
          return this.practiceApi.searchTopics(query);
        })
      )
      .subscribe({
        next: (response) => {
          this.topics.set(response.data.items);
          this.totalCount.set(response.data.totalCount);
          this.loading.set(false);
        },
        error: (err) => {
          this.error.set(err.error?.error ?? 'Unable to load topics.');
          this.loading.set(false);
        }
      });

    this.queryChanges.next('');
  }

  onQueryChange(value: string): void {
    this.query.set(value);
    this.queryChanges.next(value);
  }
}
