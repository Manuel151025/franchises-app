const API_URL = (import.meta.env.VITE_API_URL ?? 'http://localhost:5080').replace(/\/$/, '');

export class ApiError extends Error {
  constructor(message, status) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
  }
}

// Turns the backend ProblemDetails response into a readable message.
async function readErrorMessage(response) {
  const fallback = `Request failed with status ${response.status}.`;

  try {
    const body = await response.json();

    // Validation errors (400) come as { errors: { Name: ["..."], Stock: ["..."] } }
    if (body.errors) {
      const messages = Object.values(body.errors).flat();
      if (messages.length > 0) return messages.join(' ');
    }

    return body.detail || body.title || fallback;
  } catch {
    return fallback;
  }
}

/**
 * Single place where the frontend talks to the API.
 * Every page uses this function, so errors are handled the same way everywhere.
 */
export async function request(path, { method = 'GET', body } = {}) {
  let response;

  try {
    response = await fetch(`${API_URL}${path}`, {
      method,
      headers: body ? { 'Content-Type': 'application/json' } : undefined,
      body: body ? JSON.stringify(body) : undefined,
    });
  } catch {
    throw new ApiError('Could not connect to the server. Make sure the API is running.', 0);
  }

  if (!response.ok) {
    throw new ApiError(await readErrorMessage(response), response.status);
  }

  return response.status === 204 ? null : response.json();
}
