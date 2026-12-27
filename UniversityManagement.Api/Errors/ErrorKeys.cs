namespace UniversityManagement.Api.Errors;

/// <summary>Keys of Resources/errors.yaml, so that a typo does not compile.</summary>
public static class ErrorKeys
{
    public const string BadRequest = "bad_request";
    public const string NotAuth = "not_auth";
    public const string Forbidden = "forbidden";
    public const string NotFound = "not_found";
    public const string MethodNotAllowed = "method_not_allowed";
    public const string Conflict = "conflict";
    public const string PayloadTooLarge = "payload_too_large";
    public const string UnsupportedMediaType = "unsupported_media_type";
    public const string ServerError = "server_error";
    public const string UnknownError = "unknown_error";

    public const string InvalidCredentials = "invalid_credentials";
    public const string AccountDisabled = "account_disabled";
    public const string InvalidRefreshToken = "invalid_refresh_token";
    public const string InvalidCurrentPassword = "invalid_current_password";

    public const string HigherRights = "higher_rights";
    public const string OwnAccount = "own_account";
    public const string LoginTaken = "login_taken";

    public const string ValidationFailed = "validation_failed";
    public const string InvalidValue = "invalid_value";
    public const string InvalidPage = "invalid_page";
    public const string InvalidPageSize = "invalid_page_size";
    public const string InvalidSort = "invalid_sort";

    public const string Concurrency = "concurrency";
    public const string AlreadyExists = "already_exists";
    public const string RelationViolation = "relation_violation";
    public const string RecordInUse = "record_in_use";
    public const string RelatedNotFound = "related_not_found";
    public const string ControlFormInUse = "control_form_in_use";

    public const string CurriculumInUse = "curriculum_in_use";
    public const string CurriculumItemInUse = "curriculum_item_in_use";
    public const string AssignmentInUse = "assignment_in_use";
    public const string NoSubgroup = "no_subgroup";
    public const string NoSecondSubgroup = "no_second_subgroup";
    public const string LoadAlreadyAssigned = "load_already_assigned";
    public const string GroupHasAssignments = "group_has_assignments";
    public const string SemesterHasAssignments = "semester_has_assignments";

    public const string ScheduleConflict = "schedule_conflict";
    public const string LessonRecorded = "lesson_recorded";
    public const string LessonHasAttendance = "lesson_has_attendance";
    public const string LessonTypeForSchedule = "lesson_type_for_schedule";
    public const string SemesterHasSchedule = "semester_has_schedule";

    public const string AssessmentAhead = "assessment_ahead";
    public const string AssessmentHasGrades = "assessment_has_grades";
    public const string GradeHasRetake = "grade_has_retake";
    public const string NoStatement = "no_statement";
    public const string StatementExists = "statement_exists";
    public const string StatementClosed = "statement_closed";
    public const string StatementNotClosed = "statement_not_closed";
    public const string StatementIncomplete = "statement_incomplete";
    public const string RetakeExists = "retake_exists";
    public const string NoAttemptsLeft = "no_attempts_left";
    public const string NobodyToRetake = "nobody_to_retake";
    public const string CurriculumItemHasStatement = "curriculum_item_has_statement";

    public const string OtherFaculty = "other_faculty";
    public const string MovementNotAllowed = "movement_not_allowed";
    public const string StudentHasHistory = "student_has_history";

    public static string ForStatus(int? status) => status switch
    {
        400 => BadRequest,
        401 => NotAuth,
        403 => Forbidden,
        404 => NotFound,
        405 => MethodNotAllowed,
        409 => Conflict,
        413 => PayloadTooLarge,
        415 => UnsupportedMediaType,
        >= 500 => ServerError,
        _ => UnknownError
    };
}
