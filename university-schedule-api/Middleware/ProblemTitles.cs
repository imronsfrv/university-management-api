namespace university_schedule_api.Middleware;

public static class ProblemTitles
{
    public static string For(int? status) => status switch
    {
        400 => "Некорректный запрос",
        401 => "Требуется вход в систему",
        403 => "Недостаточно прав",
        404 => "Не найдено",
        405 => "Метод не поддерживается",
        409 => "Конфликт данных",
        415 => "Неподдерживаемый формат данных",
        >= 500 => "Внутренняя ошибка сервера",
        _ => "Ошибка"
    };
}
