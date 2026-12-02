import type { SimulationControls, SimulationSnapshot } from "./types";

async function request(path: string, method = "GET", body?: unknown): Promise<SimulationSnapshot> {
  const response = await fetch(path, {
    method,
    headers: body === undefined ? undefined : { "Content-Type": "application/json" },
    body: body === undefined ? undefined : JSON.stringify(body),
  });

  if (!response.ok) {
    const message = await response.text();
    throw new Error(message || `Request failed (${response.status})`);
  }

  return response.json() as Promise<SimulationSnapshot>;
}

export const getSimulation = () => request("/api/simulation");
export const runMonth = () => request("/api/simulation/month", "POST");
export const runYear = () => request("/api/simulation/year", "POST");
export const resetSimulation = () => request("/api/simulation/reset", "POST");
export const updateControls = (controls: SimulationControls) =>
  request("/api/simulation/controls", "PUT", controls);
