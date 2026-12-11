export type ApiResult<T> =
  | {ok: true; data: T}
  | {ok: false; error: string};

export async function requestClinicApi<T>(
  url: string,
  options?: RequestInit,
  fallbackError = 'Не удалось выполнить запрос к серверу',
): Promise<ApiResult<T>> {
  let response: Response;
  try {
    response = await fetch(url, options);
  } catch {
    return {
      ok: false,
      error: 'Сервер недоступен. Проверьте подключение или запуск бэкенда.',
    };
  }

  let rawText = '';
  try {
    rawText = await response.text();
  } catch {
    return {
      ok: false,
      error: 'Не удалось прочитать ответ сервера.',
    };
  }

  let parsed: unknown = null;
  if (rawText.trim().length > 0) {
    try {
      parsed = JSON.parse(rawText);
    } catch {
      return {
        ok: false,
        error: response.ok
          ? 'Сервер вернул некорректный ответ (ожидался JSON).'
          : `Ошибка сервера (HTTP ${response.status}). Ответ не содержит корректного JSON.`,
      };
    }
  }

  if (!response.ok) {
    const apiError =
      parsed &&
      typeof parsed === 'object' &&
      'error' in parsed &&
      typeof (parsed as {error?: unknown}).error === 'string' &&
      (parsed as {error: string}).error.trim().length > 0
        ? (parsed as {error: string}).error.trim()
        : `${fallbackError} (HTTP ${response.status})`;

    return {ok: false, error: apiError};
  }

  if (parsed === null) {
    return {
      ok: false,
      error: 'Сервер вернул пустой ответ вместо данных JSON.',
    };
  }

  return {ok: true, data: parsed as T};
}
