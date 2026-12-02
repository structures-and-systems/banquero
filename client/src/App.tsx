import { useCallback, useEffect, useRef, useState } from "react";
import BorrowerCloud from "./BorrowerCloud";
import { getSimulation, resetSimulation, runMonth, runYear, updateControls } from "./api";
import type { Borrower, SimulationControls, SimulationSnapshot } from "./types";

type PlaybackSpeed = 0 | 1 | 10 | 50;

const speedIntervals: Record<Exclude<PlaybackSpeed, 0>, number> = {
  1: 1_000,
  10: 100,
  50: 20,
};

const numberFormat = new Intl.NumberFormat("en-NZ", { maximumFractionDigits: 0 });

function formatAmount(value: number): string {
  return numberFormat.format(Math.round(value));
}

function statusLabel(status: string): string {
  return status.toLowerCase();
}

export default function App() {
  const [snapshot, setSnapshot] = useState<SimulationSnapshot | null>(null);
  const [controls, setControls] = useState<SimulationControls>({ interestRate: 8, economicStress: 10 });
  const [selectedBorrower, setSelectedBorrower] = useState<Borrower | null>(null);
  const [speed, setSpeed] = useState<PlaybackSpeed>(0);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const busyRef = useRef(false);
  const selectedBorrowerRef = useRef<Borrower | null>(null);
  const pendingControlsRef = useRef<SimulationControls | null>(null);

  useEffect(() => {
    selectedBorrowerRef.current = selectedBorrower;
  }, [selectedBorrower]);

  const execute = useCallback(async (operation: () => Promise<SimulationSnapshot>) => {
    if (busyRef.current) return;
    busyRef.current = true;
    setBusy(true);
    setError(null);
    try {
      const next = await operation();
      setSnapshot(next);
      setControls(next.controls);
      if (selectedBorrowerRef.current) {
        setSelectedBorrower(next.borrowers.find(borrower => borrower.id === selectedBorrowerRef.current?.id) ?? null);
      }
    } catch (reason) {
      setError(reason instanceof Error ? reason.message : "The simulation request failed.");
    } finally {
      const pendingControls = pendingControlsRef.current;
      pendingControlsRef.current = null;
      if (pendingControls) {
        try {
          const next = await updateControls(pendingControls);
          setSnapshot(next);
          setControls(next.controls);
          setError(null);
          if (selectedBorrowerRef.current) {
            setSelectedBorrower(next.borrowers.find(borrower => borrower.id === selectedBorrowerRef.current?.id) ?? null);
          }
        } catch (reason) {
          setError(reason instanceof Error ? reason.message : "The simulation controls could not be updated.");
        }
      }
      busyRef.current = false;
      setBusy(false);
    }
  }, []);

  useEffect(() => {
    void execute(getSimulation);
  }, [execute]);

  useEffect(() => {
    if (speed === 0) return;

    let cancelled = false;
    let timeout: number;
    const tick = async () => {
      if (!cancelled) await execute(runMonth);
      if (!cancelled) timeout = window.setTimeout(tick, speedIntervals[speed]);
    };

    timeout = window.setTimeout(tick, speedIntervals[speed]);
    return () => {
      cancelled = true;
      window.clearTimeout(timeout);
    };
  }, [execute, speed]);

  const saveControls = () => {
    if (busyRef.current) {
      pendingControlsRef.current = controls;
      return;
    }

    void execute(() => updateControls(controls));
  };

  const metrics = snapshot?.metrics;

  return (
    <main className="app-shell">
      <header className="topbar">
        <div className="brand-lockup">
          <div className="brand-mark" aria-hidden="true">B</div>
          <div>
            <p className="eyebrow">A household finance sandbox</p>
            <h1>Banquero <span>/ Borrower sandbox</span></h1>
          </div>
        </div>
        <div className="month-badge">
          <span className="live-dot" />
          <span>SIMULATED MONTH</span>
          <strong>{snapshot ? String(snapshot.month).padStart(2, "0") : "--"}</strong>
        </div>
      </header>

      <section className="intro-row">
        <div>
          <p className="eyebrow">Slice 0 · The borrower sandbox</p>
          <h2>One small world.<br /><em>A thousand ways to struggle.</em></h2>
        </div>
        <p className="intro-copy">
          Watch household finances shift as months pass. Change the conditions,
          run the world, and see who stays afloat.
        </p>
      </section>

      {error && <div className="error-banner" role="alert">{error}</div>}

      <section className="dashboard" aria-label="Simulation dashboard">
        <div className="visual-panel">
          <div className="panel-heading">
            <div>
              <p className="eyebrow">Population field</p>
              <h3>Borrower landscape</h3>
            </div>
            <span className="population-count">{snapshot?.borrowers.length.toLocaleString("en-NZ") ?? "—"} households</span>
          </div>
          <div className="cloud-stage">
            {snapshot && <BorrowerCloud borrowers={snapshot.borrowers} onSelect={setSelectedBorrower} />}
            {!snapshot && <div className="loading-state">Preparing the world…</div>}
            <div className="axis-label axis-x">SAVINGS <span>→</span></div>
            <div className="axis-label axis-y">DEBT <span>↑</span></div>
            <div className="axis-label axis-z">INCOME <span>↗</span></div>
          </div>
          <div className="visual-footer">
            <div className="legend" aria-label="Borrower status colours">
              <span className="legend-item"><i className="status-dot healthy" />Healthy</span>
              <span className="legend-item"><i className="status-dot stressed" />Stressed</span>
              <span className="legend-item"><i className="status-dot distressed" />Distressed</span>
              <span className="legend-item"><i className="status-dot defaulted" />Defaulted</span>
            </div>
            <p>Drag to orbit · Scroll to zoom · Select a household</p>
          </div>
          {selectedBorrower && (
            <div className="selected-card">
              <div>
                <p className="eyebrow">Household #{selectedBorrower.id}</p>
                <strong className={`selected-status ${statusLabel(selectedBorrower.status)}`}>
                  {selectedBorrower.status}
                </strong>
              </div>
              <div className="selected-values">
                <span>Savings <b>{formatAmount(selectedBorrower.savings)}</b></span>
                <span>Debt <b>{formatAmount(selectedBorrower.debt)}</b></span>
                <span>Payment <b>{formatAmount(selectedBorrower.monthlyPayment)} / mo</b></span>
              </div>
              <button className="icon-button" onClick={() => setSelectedBorrower(null)} aria-label="Close household details">×</button>
            </div>
          )}
        </div>

        <aside className="side-column">
          <section className="panel metrics-panel">
            <div className="panel-heading compact">
              <div>
                <p className="eyebrow">At a glance</p>
                <h3>Household health</h3>
              </div>
              <span className="metric-count">{snapshot?.borrowers.length.toLocaleString("en-NZ") ?? "—"}</span>
            </div>
            <div className="status-list">
              <MetricRow label="Healthy" value={metrics?.healthy} status="healthy" />
              <MetricRow label="Stressed" value={metrics?.stressed} status="stressed" />
              <MetricRow label="Distressed" value={metrics?.distressed} status="distressed" />
              <MetricRow label="Defaulted" value={metrics?.defaulted} status="defaulted" />
            </div>
            <div className="average-grid">
              <div>
                <span>AVERAGE SAVINGS</span>
                <strong>{metrics ? formatAmount(metrics.averageSavings) : "—"}</strong>
              </div>
              <div>
                <span>AVERAGE DEBT</span>
                <strong>{metrics ? formatAmount(metrics.averageDebt) : "—"}</strong>
              </div>
            </div>
          </section>

          <section className="panel controls-panel">
            <div className="panel-heading compact">
              <div>
                <p className="eyebrow">Change the conditions</p>
                <h3>World controls</h3>
              </div>
              <span className="control-icon" aria-hidden="true">⌁</span>
            </div>
            <SliderControl
              label="Interest rate"
              value={controls.interestRate}
              min={0}
              max={30}
              suffix="%"
              onChange={value => setControls(current => ({ ...current, interestRate: value }))}
              onCommit={saveControls}
            />
            <SliderControl
              label="Economic stress"
              value={controls.economicStress}
              min={0}
              max={100}
              suffix=""
              onChange={value => setControls(current => ({ ...current, economicStress: value }))}
              onCommit={saveControls}
            />
            <div className="control-note">Changes take effect in the next simulated month.</div>
          </section>

          <section className="panel playback-panel">
            <div className="panel-heading compact">
              <div>
                <p className="eyebrow">Advance time</p>
                <h3>Simulation controls</h3>
              </div>
            </div>
            <div className="action-buttons">
              <button className="button button-primary" onClick={() => void execute(runMonth)} disabled={!snapshot || busy}>
                <span aria-hidden="true">▶</span> Run month
              </button>
              <button className="button button-secondary" onClick={() => void execute(runYear)} disabled={!snapshot || busy}>
                Run year <span aria-hidden="true">↗</span>
              </button>
            </div>
            <div className="playback-row">
              <label htmlFor="playback-speed">PLAYBACK</label>
              <select
                id="playback-speed"
                value={speed}
                onChange={event => setSpeed(Number(event.target.value) as PlaybackSpeed)}
              >
                <option value={0}>Paused</option>
                <option value={1}>1×</option>
                <option value={10}>10×</option>
                <option value={50}>50×</option>
              </select>
              <button className="reset-button" onClick={() => {
                setSpeed(0);
                void execute(resetSimulation);
              }} disabled={!snapshot || busy}>
                Reset
              </button>
            </div>
          </section>
        </aside>
      </section>
      <footer className="page-footer">
        <span>AN EXPERIMENTAL SIMULATION · NOT A FINANCIAL MODEL</span>
        <span>1000 households · one month at a time</span>
      </footer>
    </main>
  );
}

interface MetricRowProps {
  label: string;
  value?: number;
  status: string;
}

function MetricRow({ label, value, status }: MetricRowProps) {
  return (
    <div className="metric-row">
      <span className="metric-label"><i className={`status-dot ${status}`} />{label}</span>
      <strong>{value?.toLocaleString("en-NZ") ?? "—"}</strong>
    </div>
  );
}

interface SliderControlProps {
  label: string;
  value: number;
  min: number;
  max: number;
  suffix: string;
  onChange: (value: number) => void;
  onCommit: () => void;
}

function SliderControl({ label, value, min, max, suffix, onChange, onCommit }: SliderControlProps) {
  return (
    <label className="slider-control">
      <span className="slider-heading">
        <span>{label}</span>
        <strong>{value}{suffix}</strong>
      </span>
      <input
        type="range"
        min={min}
        max={max}
        value={value}
        onChange={event => onChange(Number(event.target.value))}
        onPointerUp={onCommit}
        onKeyUp={onCommit}
        aria-label={label}
      />
      <span className="slider-scale"><span>{min}{suffix}</span><span>{max}{suffix}</span></span>
    </label>
  );
}
