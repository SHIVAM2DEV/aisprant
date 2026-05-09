export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

export interface Topic {
  id: string;
  name: string;
  slug: string;
  parentTopic?: string | null;
  questionCount: number;
}

export interface QuestionOption {
  key: string;
  text: string;
}

export interface QuestionPractice {
  id: string;
  topicId: string;
  topicName: string;
  text: string;
  options: QuestionOption[];
  difficulty: 'Easy' | 'Medium' | 'Hard' | number;
}

export interface StartPreparationSessionRequest {
  topicId: string;
  count: number;
}

export interface PreparationSession {
  id: string;
  topicId: string;
  topicName: string;
  requestedQuestionCount: number;
  answeredCount: number;
  correctCount: number;
  totalSeconds: number;
  startedAt: string;
  submittedAt?: string | null;
  questions: PreparationQuestion[];
}

export interface PreparationQuestion {
  id: string;
  questionId: string;
  text: string;
  options: QuestionOption[];
  difficulty: 'Easy' | 'Medium' | 'Hard' | number;
  selectedAnswer?: string | number | null;
  isCorrect?: boolean | null;
  timeSpentSeconds: number;
}

export interface SubmitPreparationAnswerRequest {
  questionId: string;
  selectedAnswer: string;
  timeSpentSeconds: number;
}

export interface PreparationAnswerFeedback {
  questionId: string;
  selectedAnswer: string | number;
  correctAnswer: string | number;
  isCorrect: boolean;
  explanation: string;
  correctCount: number;
  answeredCount: number;
}

export interface PreparationSessionResult {
  sessionId: string;
  totalQuestions: number;
  answeredCount: number;
  correctCount: number;
  wrongCount: number;
  accuracyPercent: number;
  totalSeconds: number;
  averageSecondsPerQuestion: number;
}

export interface StartRealExamSessionRequest {
  topicId: string;
  count: number;
}

export interface RealExamSession {
  id: string;
  topicId: string;
  topicName: string;
  requestedQuestionCount: number;
  answeredCount: number;
  markedForReviewCount: number;
  totalSeconds: number;
  startedAt: string;
  submittedAt?: string | null;
  questions: RealExamQuestion[];
}

export interface RealExamQuestion {
  id: string;
  questionId: string;
  text: string;
  options: QuestionOption[];
  difficulty: 'Easy' | 'Medium' | 'Hard' | number;
  selectedAnswer?: string | number | null;
  isMarkedForReview: boolean;
  timeSpentSeconds: number;
}

export interface SaveRealExamAnswerRequest {
  questionId: string;
  selectedAnswer?: string | null;
  timeSpentSeconds: number;
}

export interface MarkRealExamQuestionRequest {
  questionId: string;
  isMarkedForReview: boolean;
}

export interface RealExamSessionResult {
  sessionId: string;
  totalQuestions: number;
  answeredCount: number;
  skippedCount: number;
  correctCount: number;
  wrongCount: number;
  markedForReviewCount: number;
  score: number;
  accuracyPercent: number;
  totalSeconds: number;
  averageSecondsPerQuestion: number;
}

export interface TopicPerformance {
  topicName: string;
  totalQuestions: number;
  correctCount: number;
  wrongCount: number;
  accuracyPercent: number;
  averageSecondsPerQuestion: number;
}

export interface SessionAnalytics {
  sessionId: string;
  mode: string | number;
  accuracyPercent: number;
  averageSecondsPerQuestion: number;
  strongTopics: TopicPerformance[];
  weakTopics: TopicPerformance[];
  topicsNeedingImprovement: TopicPerformance[];
  mostMistakesArea: string;
  createdAt: string;
}

export interface RecentSession {
  sessionId: string;
  topicName: string;
  mode: string | number;
  score: number;
  totalQuestions: number;
  accuracyPercent: number;
  totalSeconds: number;
  startedAt: string;
}

export interface DashboardAnalytics {
  totalQuestionsSolved: number;
  accuracyPercent: number;
  practiceStreakDays: number;
  weakTopics: TopicPerformance[];
  strongTopics: TopicPerformance[];
  recentSessions: RecentSession[];
  mostMistakesArea: string;
  averageSecondsPerQuestion: number;
  weeklyGrowthSummary: string;
}

export interface AdminMonitoring {
  totalRegisteredUsers: number;
  dailyActiveUsers: number;
  liveOnlineStudents: number;
  quizParticipationLast7Days: number;
  topicPopularity: { name: string; count: number }[];
}

export interface AdminQuestion {
  id: string;
  topicId: string;
  topicName: string;
  text: string;
  textHi: string;
  options: QuestionOption[];
  optionsHi: QuestionOption[];
  correctAnswer: string | number;
  explanation: string;
  explanationHi: string;
  difficulty: 'Easy' | 'Medium' | 'Hard' | number;
}

export interface UpsertQuestionRequest {
  topicId: string;
  text: string;
  textHi: string;
  optionA: string;
  optionAHi: string;
  optionB: string;
  optionBHi: string;
  optionC: string;
  optionCHi: string;
  optionD: string;
  optionDHi: string;
  correctAnswer: 'A' | 'B' | 'C' | 'D';
  explanation: string;
  explanationHi: string;
  difficulty: 'Easy' | 'Medium' | 'Hard';
  tags?: string;
}

export interface UpsertTopicRequest {
  name: string;
  slug?: string;
  parentTopic?: string;
}

export interface AdminUser {
  id: string;
  userId: string;
  displayName: string;
  role: 'Admin' | 'Student' | string;
  isActive: boolean;
  dailyGoalQuestions: number;
  xp: number;
  level: number;
  lastSeenAt?: string | null;
  createdAt: string;
}

export interface UpdateUserRequest {
  displayName: string;
  role: 'Admin' | 'Student';
  isActive: boolean;
  dailyGoalQuestions: number;
}

export interface AuditLog {
  id: string;
  adminUserId: string;
  action: string;
  entityName: string;
  entityId: string;
  details: string;
  createdAt: string;
}

export interface WeeklyTrendPoint {
  date: string;
  questionsSolved: number;
  accuracyPercent: number;
  practiceSeconds: number;
}

export interface WeakToStrongMovement {
  topicName: string;
  previousAccuracyPercent: number;
  currentAccuracyPercent: number;
  movement: string;
}

export interface WeeklyReport {
  id: string;
  weekStartDate: string;
  weekEndDate: string;
  totalQuestionsSolved: number;
  totalPracticeSeconds: number;
  accuracyTrendPercent: number;
  topicProgress: TopicPerformance[];
  improvementGraph: WeeklyTrendPoint[];
  weakToStrongMovement: WeakToStrongMovement[];
  createdAt: string;
}
