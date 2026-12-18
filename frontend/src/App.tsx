import { useCallback, useEffect, useState, type FormEvent } from 'react'
import {
  createStudent,
  deleteStudent,
  getStudents,
  updateStudent,
  type Student,
  type StudentInput,
} from './api'

const empty = { name: '', email: '', course: '', age: '' }
type FormState = typeof empty
type Notice = { type: 'success' | 'error'; text: string }

const inputClass =
  'w-full rounded border border-slate-300 px-3 py-2 text-sm focus:border-indigo-500 focus:outline-none focus:ring-1 focus:ring-indigo-500'

export default function App() {
  const [students, setStudents] = useState<Student[]>([])
  const [loading, setLoading] = useState(true)
  const [form, setForm] = useState<FormState>(empty)
  const [editingId, setEditingId] = useState<number | null>(null)
  const [saving, setSaving] = useState(false)
  const [notice, setNotice] = useState<Notice | null>(null)

  const load = useCallback(async () => {
    try {
      setStudents(await getStudents())
    } catch (e) {
      setNotice({ type: 'error', text: (e as Error).message })
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => {
    load()
  }, [load])

  const reset = () => {
    setForm(empty)
    setEditingId(null)
  }

  const startEdit = (s: Student) => {
    setEditingId(s.id)
    setForm({ name: s.name, email: s.email, course: s.course, age: String(s.age) })
    setNotice(null)
  }

  const submit = async (e: FormEvent) => {
    e.preventDefault()
    const input: StudentInput = {
      name: form.name,
      email: form.email,
      course: form.course,
      age: Number(form.age),
    }
    setSaving(true)
    try {
      if (editingId === null) {
        await createStudent(input)
        setNotice({ type: 'success', text: 'Student added successfully.' })
      } else {
        await updateStudent(editingId, input)
        setNotice({ type: 'success', text: 'Student updated successfully.' })
      }
      reset()
      await load()
    } catch (err) {
      setNotice({ type: 'error', text: (err as Error).message })
    } finally {
      setSaving(false)
    }
  }

  const remove = async (s: Student) => {
    if (!window.confirm(`Delete student "${s.name}"?`)) return
    try {
      await deleteStudent(s.id)
      if (editingId === s.id) reset()
      setNotice({ type: 'success', text: 'Student deleted.' })
    } catch (err) {
      setNotice({ type: 'error', text: (err as Error).message })
    }
    await load()
  }

  const field = (key: keyof FormState, label: string, type = 'text') => (
    <label className="block text-sm font-medium text-slate-700">
      {label}
      <input
        className={`${inputClass} mt-1`}
        type={type}
        value={form[key]}
        onChange={(e) => setForm({ ...form, [key]: e.target.value })}
        required
        {...(key === 'age' ? { min: 16, max: 100 } : {})}
      />
    </label>
  )

  return (
    <div className="min-h-screen bg-slate-100 p-6">
      <div className="mx-auto max-w-4xl space-y-6">
        <h1 className="text-2xl font-bold text-slate-900">Student Management</h1>

        {notice && (
          <div
            role="alert"
            className={`flex justify-between rounded p-3 text-sm ${
              notice.type === 'success' ? 'bg-green-100 text-green-800' : 'bg-red-100 text-red-800'
            }`}
          >
            <span>{notice.text}</span>
            <button aria-label="Dismiss" onClick={() => setNotice(null)}>
              ✕
            </button>
          </div>
        )}

        <form onSubmit={submit} className="space-y-4 rounded bg-white p-5 shadow">
          <h2 className="text-lg font-semibold">
            {editingId === null ? 'Add Student' : `Edit Student #${editingId}`}
          </h2>
          <div className="grid gap-4 sm:grid-cols-2">
            {field('name', 'Name')}
            {field('email', 'Email', 'email')}
            {field('course', 'Course')}
            {field('age', 'Age', 'number')}
          </div>
          <div className="flex gap-2">
            <button
              type="submit"
              disabled={saving}
              className="rounded bg-indigo-600 px-4 py-2 text-sm font-medium text-white hover:bg-indigo-700 disabled:opacity-50"
            >
              {editingId === null ? 'Add' : 'Save changes'}
            </button>
            {editingId !== null && (
              <button
                type="button"
                onClick={reset}
                className="rounded border border-slate-300 px-4 py-2 text-sm hover:bg-slate-50"
              >
                Cancel
              </button>
            )}
          </div>
        </form>

        <div className="overflow-x-auto rounded bg-white shadow">
          <table className="w-full text-left text-sm">
            <thead className="bg-slate-50 text-slate-600">
              <tr>
                {['ID', 'Name', 'Email', 'Course', 'Age', 'Actions'].map((h) => (
                  <th key={h} className="px-4 py-3 font-semibold">
                    {h}
                  </th>
                ))}
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {loading ? (
                <tr>
                  <td colSpan={6} className="px-4 py-6 text-center text-slate-500">
                    Loading…
                  </td>
                </tr>
              ) : students.length === 0 ? (
                <tr>
                  <td colSpan={6} className="px-4 py-6 text-center text-slate-500">
                    No students found.
                  </td>
                </tr>
              ) : (
                students.map((s) => (
                  <tr key={s.id}>
                    <td className="px-4 py-3">{s.id}</td>
                    <td className="px-4 py-3">{s.name}</td>
                    <td className="px-4 py-3">{s.email}</td>
                    <td className="px-4 py-3">{s.course}</td>
                    <td className="px-4 py-3">{s.age}</td>
                    <td className="space-x-2 px-4 py-3">
                      <button
                        onClick={() => startEdit(s)}
                        className="rounded bg-amber-100 px-3 py-1 text-amber-800 hover:bg-amber-200"
                      >
                        Edit
                      </button>
                      <button
                        onClick={() => remove(s)}
                        className="rounded bg-red-100 px-3 py-1 text-red-800 hover:bg-red-200"
                      >
                        Delete
                      </button>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  )
}
