# Database Schema

## `app_users`

- `id` UUID primary key
- `user_id` unique, required
- `password_hash` required
- `display_name` required
- `role` Student/Admin
- `xp`
- `level`
- `daily_goal_questions`
- `last_seen_at`
- `is_active`
- `created_at`
- `updated_at`

## `topics`

- `id` UUID primary key
- `name` indexed
- `slug` unique
- `parent_topic`
- `created_at`
- `updated_at`
- `is_deleted`

Seed topics:

- Percentage
- Profit & Loss
- Polity
- Coding-Decoding
- English Grammar
- History
- Reasoning

## `questions`

- `id` UUID primary key
- `topic_id` foreign key to `topics`
- `text`
- `text_hi`
- `option_a`
- `option_a_hi`
- `option_b`
- `option_b_hi`
- `option_c`
- `option_c_hi`
- `option_d`
- `option_d_hi`
- `correct_answer`
- `explanation`
- `explanation_hi`
- `difficulty`
- `tags`
- `is_deleted`
- `created_at`
- `updated_at`

English/Hindi fields allow instant language switching without duplicating question rows.

## `practice_sessions`

- `id` UUID primary key
- `user_id` foreign key to `app_users`
- `mode`
- `started_at`
- `submitted_at`
- `requested_question_count`
- `score`
- `accuracy_percent`
- `total_seconds`

Preparation Mode uses `practice_sessions` with `mode = Preparation`.
The selected question set is locked when a session starts by creating one nullable `user_answers` row per selected question.
Real Exam Mode uses the same structure with `mode = RealExam`; correctness is calculated only on final submit.

## `user_answers`

- `id` UUID primary key
- `practice_session_id` foreign key to `practice_sessions`
- `question_id` foreign key to `questions`
- `selected_answer`
- `is_correct`
- `is_marked_for_review`
- `time_spent_seconds`
- `created_at`

For Preparation Mode, `selected_answer` starts as null and is filled when the user selects an option.
For Real Exam Mode, `is_marked_for_review` powers the navigation panel and can be true with or without a selected answer.

## `performance_analytics`

- `id` UUID primary key
- `user_id` foreign key to `app_users`
- `practice_session_id` unique foreign key to `practice_sessions`
- `accuracy_percent`
- `average_seconds_per_question`
- `strong_topics_json`
- `weak_topics_json`
- `improvement_topics_json`
- `most_mistakes_area`
- `created_at`

Generated after each submitted Preparation or Real Exam session. Topic lists are stored as JSON so the dashboard and result page can render fast without recalculating session-level analytics on every request.

## `weekly_reports`

- `id` UUID primary key
- `user_id` foreign key to `app_users`
- `week_start_date`
- `week_end_date`
- `total_questions_solved`
- `total_practice_seconds`
- `accuracy_trend_percent`
- `topic_progress_json`
- `weak_to_strong_movement_json`
- `created_at`

Generated on demand for the selected week and persisted as a weekly snapshot. The current implementation refreshes the snapshot when requested so active-week analysis stays current.

## `refresh_tokens`

- `id` UUID primary key
- `user_id` foreign key to `app_users`
- `token_hash` unique SHA-256 hash
- `device_name`
- `ip_address`
- `created_at`
- `expires_at`
- `revoked_at`

Used for refresh-token authentication and device/session management.

## `admin_audit_logs`

- `id` UUID primary key
- `admin_user_id` foreign key to `app_users`
- `action`
- `entity_name`
- `entity_id`
- `details`
- `ip_address`
- `created_at`

Tracks question creation, edits, deletion, topic management, daily quiz changes, and user management actions.

## `daily_quizzes`

- `id` UUID primary key
- `quiz_date` unique
- `topic_id` foreign key to `topics`
- `question_count`
- `difficulty`
- `created_at`
- `updated_at`

## Key Indexes

- `users(user_id)` unique
- `users(role, is_active)`
- `topics(slug)` unique
- `topics(name)`
- `questions(topic_id, difficulty)`
- `practice_sessions(user_id, started_at)`
- `user_answers(practice_session_id, question_id)` unique
- `user_answers(question_id, is_correct)`
- `performance_analytics(practice_session_id)` unique
- `performance_analytics(user_id, created_at)`
- `weekly_reports(user_id, week_start_date)` unique
- `refresh_tokens(token_hash)` unique
- `refresh_tokens(user_id, revoked_at, expires_at)`
- `admin_audit_logs(admin_user_id, created_at)`
- `admin_audit_logs(action, created_at)`
- `daily_quizzes(quiz_date)` unique
