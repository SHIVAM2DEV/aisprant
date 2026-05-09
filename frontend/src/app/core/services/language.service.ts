import { Injectable, computed, signal } from '@angular/core';

type Language = 'en' | 'hi';

const storageKey = 'aspirant.language';
const translations: Record<Language, Record<string, string>> = {
  en: {
    dashboard: 'Dashboard',
    topics: 'Topics',
    logout: 'Logout',
    login: 'Login',
    start: 'Start',
    practice: 'Practice',
    startPractice: 'Start practice',
    weeklyAnalysis: 'Weekly analysis'
  },
  hi: {
    dashboard: 'डैशबोर्ड',
    topics: 'विषय',
    logout: 'लॉगआउट',
    login: 'लॉगिन',
    start: 'शुरू करें',
    practice: 'अभ्यास',
    startPractice: 'अभ्यास शुरू करें',
    weeklyAnalysis: 'साप्ताहिक विश्लेषण'
  }
};

@Injectable({ providedIn: 'root' })
export class LanguageService {
  private readonly current = signal<Language>(this.read());
  readonly language = computed(() => this.current());
  readonly isHindi = computed(() => this.current() === 'hi');

  toggle(): void {
    this.set(this.current() === 'en' ? 'hi' : 'en');
  }

  set(language: Language): void {
    localStorage.setItem(storageKey, language);
    this.current.set(language);
    document.documentElement.lang = language;
  }

  t(key: string): string {
    return translations[this.current()][key] ?? translations.en[key] ?? key;
  }

  private read(): Language {
    const saved = localStorage.getItem(storageKey);
    return saved === 'hi' ? 'hi' : 'en';
  }
}
