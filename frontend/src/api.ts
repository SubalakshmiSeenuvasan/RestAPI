export interface Student {
  id: number
  name: string
  email: string
  course: string
  age: number
}

export type StudentInput = Omit<Student, 'id'>

const BASE_URL = (import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5189').replace(/\/$/, '')
const URL = `${BASE_URL}/api/students`

async function request(input: string, init?: RequestInit): Promise<Response> {
  let res: Response
  try {
    res = await fetch(input, {
      ...init,
      headers: { 'Content-Type': 'application/json', ...init?.headers },
    })
  } catch {
    throw new Error('Cannot reach the API. Is the backend running?')
  }
  if (!res.ok) {
    let message = `Request failed (${res.status})`
    try {
      const problem = await res.json()
      if (problem.errors) message = Object.values<string[]>(problem.errors).flat().join(' ')
      else if (problem.detail) message = problem.detail
    } catch {
      if (res.status === 404) message = 'Student not found.'
    }
    throw new Error(message)
  }
  return res
}

export const getStudents = async (): Promise<Student[]> => (await request(URL)).json()

export const createStudent = async (s: StudentInput): Promise<Student> =>
  (await request(URL, { method: 'POST', body: JSON.stringify(s) })).json()

export const updateStudent = async (id: number, s: StudentInput): Promise<void> => {
  await request(`${URL}/${id}`, { method: 'PUT', body: JSON.stringify(s) })
}

export const deleteStudent = async (id: number): Promise<void> => {
  await request(`${URL}/${id}`, { method: 'DELETE' })
}
