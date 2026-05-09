import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TopNavComponent } from '../../shared/top-nav.component';

@Component({
  selector: 'app-landing-page',
  imports: [RouterLink, TopNavComponent],
  template: `
    <main class="page-shell">
      <app-top-nav />

      <section class="container-narrow grid gap-8 pt-8 md:grid-cols-[1.1fr_0.9fr] md:items-center md:pt-16">
        <div>
          <p class="eyebrow mb-3">Question practice. No noise.</p>
          <h1 class="max-w-2xl text-4xl font-black leading-tight text-white sm:text-5xl md:text-6xl">
            ASPIRANT
          </h1>
          <p class="mt-4 max-w-xl text-base leading-7 text-zinc-300 md:text-lg">
            A fast, mobile-first practice platform for government exam aspirants. Search a topic,
            choose question count, practice, and see where your performance is moving.
          </p>
          <div class="mt-6 grid max-w-xl grid-cols-3 gap-2">
            <div class="panel-soft p-3">
              <p class="text-xl font-black text-white">2</p>
              <p class="text-xs text-zinc-400">Modes</p>
            </div>
            <div class="panel-soft p-3">
              <p class="text-xl font-black text-white">7</p>
              <p class="text-xs text-zinc-400">Seed topics</p>
            </div>
            <div class="panel-soft p-3">
              <p class="text-xl font-black text-white">Live</p>
              <p class="text-xs text-zinc-400">Analytics</p>
            </div>
          </div>
          <div class="mt-7 flex flex-col gap-3 sm:flex-row">
            <a routerLink="/register" class="btn btn-primary grid place-items-center">Create account</a>
            <a routerLink="/login" class="btn btn-secondary grid place-items-center">Login</a>
          </div>
        </div>

        <div class="panel p-4">
          <div class="mb-4 flex items-center justify-between">
            <span class="text-sm font-bold text-zinc-200">Today</span>
            <span class="rounded-md bg-[#20d6b5]/15 px-2 py-1 text-xs font-bold text-[#6ff3dd]">Prep Mode</span>
          </div>
          <div class="mb-4 rounded-lg border border-white/10 bg-black/20 p-4">
            <p class="text-sm text-zinc-400">Accuracy trend</p>
            <div class="mt-3 flex h-24 items-end gap-2">
              @for (bar of bars; track bar) {
                <span class="flex-1 rounded-t-md bg-gradient-to-t from-[#20d6b5] to-[#f8c35c]" [style.height.%]="bar"></span>
              }
            </div>
          </div>
          <div class="space-y-3">
            @for (topic of topics; track topic.name) {
              <div class="flex items-center justify-between rounded-lg border border-white/10 bg-white/[0.04] p-3">
                <div>
                  <p class="font-bold text-white">{{ topic.name }}</p>
                  <p class="text-sm text-zinc-400">{{ topic.meta }}</p>
                </div>
                <p class="text-sm font-black text-[#20d6b5]">{{ topic.accuracy }}</p>
              </div>
            }
          </div>
        </div>
      </section>
    </main>
  `
})
export class LandingPage {
  readonly bars = [42, 54, 48, 66, 72, 82, 76];
  readonly topics = [
    { name: 'Percentage', meta: '20 questions ready', accuracy: '82%' },
    { name: 'Polity', meta: 'weak area detected', accuracy: '54%' },
    { name: 'Coding-Decoding', meta: 'speed improving', accuracy: '76%' }
  ];
}
