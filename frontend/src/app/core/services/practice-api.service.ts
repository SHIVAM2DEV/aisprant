import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/auth.models';
import {
  AdminMonitoring,
  AdminQuestion,
  AdminUser,
  AuditLog,
  PagedResult,
  PreparationAnswerFeedback,
  PreparationSession,
  PreparationSessionResult,
  QuestionPractice,
  DashboardAnalytics,
  RealExamSession,
  RealExamSessionResult,
  SaveRealExamAnswerRequest,
  SessionAnalytics,
  StartPreparationSessionRequest,
  StartRealExamSessionRequest,
  SubmitPreparationAnswerRequest,
  Topic,
  UpdateUserRequest,
  UpsertQuestionRequest,
  UpsertTopicRequest,
  WeeklyReport
} from '../models/practice.models';

@Injectable({ providedIn: 'root' })
export class PracticeApiService {
  constructor(private readonly http: HttpClient) {}

  searchTopics(query: string, page = 1, pageSize = 20): Observable<ApiResponse<PagedResult<Topic>>> {
    let params = new HttpParams().set('page', page).set('pageSize', pageSize);

    if (query.trim()) {
      params = params.set('query', query.trim());
    }

    return this.http.get<ApiResponse<PagedResult<Topic>>>(`${environment.apiUrl}/topics`, { params });
  }

  getTopic(topicId: string): Observable<ApiResponse<Topic>> {
    return this.http.get<ApiResponse<Topic>>(`${environment.apiUrl}/topics/${topicId}`);
  }

  getPracticeSet(topicId: string, count: number): Observable<ApiResponse<QuestionPractice[]>> {
    const params = new HttpParams().set('topicId', topicId).set('count', count);
    return this.http.get<ApiResponse<QuestionPractice[]>>(`${environment.apiUrl}/questions/practice-set`, {
      params
    });
  }

  startPreparationSession(
    payload: StartPreparationSessionRequest
  ): Observable<ApiResponse<PreparationSession>> {
    return this.http.post<ApiResponse<PreparationSession>>(
      `${environment.apiUrl}/preparation-sessions`,
      payload
    );
  }

  getPreparationSession(sessionId: string): Observable<ApiResponse<PreparationSession>> {
    return this.http.get<ApiResponse<PreparationSession>>(
      `${environment.apiUrl}/preparation-sessions/${sessionId}`
    );
  }

  submitPreparationAnswer(
    sessionId: string,
    payload: SubmitPreparationAnswerRequest
  ): Observable<ApiResponse<PreparationAnswerFeedback>> {
    return this.http.post<ApiResponse<PreparationAnswerFeedback>>(
      `${environment.apiUrl}/preparation-sessions/${sessionId}/answers`,
      payload
    );
  }

  submitPreparationSession(
    sessionId: string,
    totalSeconds: number
  ): Observable<ApiResponse<PreparationSessionResult>> {
    return this.http.post<ApiResponse<PreparationSessionResult>>(
      `${environment.apiUrl}/preparation-sessions/${sessionId}/submit`,
      { totalSeconds }
    );
  }

  startRealExamSession(payload: StartRealExamSessionRequest): Observable<ApiResponse<RealExamSession>> {
    return this.http.post<ApiResponse<RealExamSession>>(
      `${environment.apiUrl}/real-exam-sessions`,
      payload
    );
  }

  getRealExamSession(sessionId: string): Observable<ApiResponse<RealExamSession>> {
    return this.http.get<ApiResponse<RealExamSession>>(
      `${environment.apiUrl}/real-exam-sessions/${sessionId}`
    );
  }

  saveRealExamAnswer(
    sessionId: string,
    payload: SaveRealExamAnswerRequest
  ): Observable<ApiResponse<RealExamSession>> {
    return this.http.post<ApiResponse<RealExamSession>>(
      `${environment.apiUrl}/real-exam-sessions/${sessionId}/answers`,
      payload
    );
  }

  markRealExamQuestion(
    sessionId: string,
    questionId: string,
    isMarkedForReview: boolean
  ): Observable<ApiResponse<RealExamSession>> {
    return this.http.post<ApiResponse<RealExamSession>>(
      `${environment.apiUrl}/real-exam-sessions/${sessionId}/mark-review`,
      { questionId, isMarkedForReview }
    );
  }

  submitRealExamSession(
    sessionId: string,
    totalSeconds: number
  ): Observable<ApiResponse<RealExamSessionResult>> {
    return this.http.post<ApiResponse<RealExamSessionResult>>(
      `${environment.apiUrl}/real-exam-sessions/${sessionId}/submit`,
      { totalSeconds }
    );
  }

  getDashboardAnalytics(): Observable<ApiResponse<DashboardAnalytics>> {
    return this.http.get<ApiResponse<DashboardAnalytics>>(`${environment.apiUrl}/analytics/dashboard`);
  }

  getSessionAnalytics(sessionId: string): Observable<ApiResponse<SessionAnalytics>> {
    return this.http.get<ApiResponse<SessionAnalytics>>(
      `${environment.apiUrl}/analytics/sessions/${sessionId}`
    );
  }

  getCurrentWeeklyReport(): Observable<ApiResponse<WeeklyReport>> {
    return this.http.get<ApiResponse<WeeklyReport>>(`${environment.apiUrl}/weekly-reports/current`);
  }

  getWeeklyReport(weekStartDate: string): Observable<ApiResponse<WeeklyReport>> {
    return this.http.get<ApiResponse<WeeklyReport>>(
      `${environment.apiUrl}/weekly-reports/${weekStartDate}`
    );
  }

  getAdminMonitoring(): Observable<ApiResponse<AdminMonitoring>> {
    return this.http.get<ApiResponse<AdminMonitoring>>(`${environment.apiUrl}/admin/monitoring`);
  }

  getAdminQuestions(page = 1, pageSize = 20): Observable<ApiResponse<PagedResult<AdminQuestion>>> {
    const params = new HttpParams().set('page', page).set('pageSize', pageSize);
    return this.http.get<ApiResponse<PagedResult<AdminQuestion>>>(`${environment.apiUrl}/admin/questions`, {
      params
    });
  }

  createAdminQuestion(payload: UpsertQuestionRequest): Observable<ApiResponse<AdminQuestion>> {
    return this.http.post<ApiResponse<AdminQuestion>>(`${environment.apiUrl}/admin/questions`, payload);
  }

  deleteAdminQuestion(id: string): Observable<ApiResponse<object>> {
    return this.http.delete<ApiResponse<object>>(`${environment.apiUrl}/admin/questions/${id}`);
  }

  getAdminTopics(page = 1, pageSize = 50): Observable<ApiResponse<PagedResult<Topic>>> {
    const params = new HttpParams().set('page', page).set('pageSize', pageSize);
    return this.http.get<ApiResponse<PagedResult<Topic>>>(`${environment.apiUrl}/admin/topics`, { params });
  }

  createAdminTopic(payload: UpsertTopicRequest): Observable<ApiResponse<Topic>> {
    return this.http.post<ApiResponse<Topic>>(`${environment.apiUrl}/admin/topics`, payload);
  }

  deleteAdminTopic(id: string): Observable<ApiResponse<object>> {
    return this.http.delete<ApiResponse<object>>(`${environment.apiUrl}/admin/topics/${id}`);
  }

  getAdminUsers(page = 1, pageSize = 20): Observable<ApiResponse<PagedResult<AdminUser>>> {
    const params = new HttpParams().set('page', page).set('pageSize', pageSize);
    return this.http.get<ApiResponse<PagedResult<AdminUser>>>(`${environment.apiUrl}/admin/users`, { params });
  }

  updateAdminUser(id: string, payload: UpdateUserRequest): Observable<ApiResponse<AdminUser>> {
    return this.http.put<ApiResponse<AdminUser>>(`${environment.apiUrl}/admin/users/${id}`, payload);
  }

  getAuditLogs(page = 1, pageSize = 20): Observable<ApiResponse<PagedResult<AuditLog>>> {
    const params = new HttpParams().set('page', page).set('pageSize', pageSize);
    return this.http.get<ApiResponse<PagedResult<AuditLog>>>(`${environment.apiUrl}/admin/audit-logs`, {
      params
    });
  }
}
