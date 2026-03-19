import { useEffect, useState } from 'react'
import './App.css'

type QuickTask = {
  domain: string
  title: string
  minutes: number
}

type DomainStatus = {
  domain: string
  progressPercent: number
}

type Dashboard = {
  greeting: string
  balanceScore: number
  mustWinToday: QuickTask[]
  domainStatus: DomainStatus[]
}

function App() {
  const [dashboard, setDashboard] = useState<Dashboard | null>(null)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    fetch('/api/lifeos/dashboard')
      .then((res) => {
        if (!res.ok) throw new Error('API request failed')
        return res.json()
      })
      .then(setDashboard)
      .catch(() => setError('Could not load API data. Start backend on port 5217.'))
  }, [])

  return (
    <main className="container">
      <h1>LifeOS</h1>
      <p className="subtitle">Your day, auto-balanced.</p>

      {error && <div className="error">{error}</div>}

      {dashboard && (
        <>
          <section className="card">
            <h2>{dashboard.greeting}</h2>
            <p className="score">Balance score: {dashboard.balanceScore}</p>
          </section>

          <section className="card">
            <h3>Must win today</h3>
            <ul>
              {dashboard.mustWinToday.map((task) => (
                <li key={task.title}>
                  <strong>{task.domain}</strong>: {task.title} ({task.minutes} min)
                </li>
              ))}
            </ul>
          </section>

          <section className="card">
            <h3>Life domains</h3>
            <ul>
              {dashboard.domainStatus.map((domain) => (
                <li key={domain.domain}>
                  {domain.domain}: {domain.progressPercent}%
                </li>
              ))}
            </ul>
          </section>
        </>
      )}
    </main>
  )
}

export default App
