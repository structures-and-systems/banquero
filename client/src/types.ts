export type BorrowerStatus = "Healthy" | "Stressed" | "Distressed" | "Defaulted";

export interface Borrower {
  id: number;
  income: number;
  expenses: number;
  savings: number;
  debt: number;
  monthlyPayment: number;
  status: BorrowerStatus;
}

export interface SimulationControls {
  interestRate: number;
  economicStress: number;
}

export interface SimulationMetrics {
  healthy: number;
  stressed: number;
  distressed: number;
  defaulted: number;
  averageSavings: number;
  averageDebt: number;
}

export interface SimulationSnapshot {
  month: number;
  controls: SimulationControls;
  metrics: SimulationMetrics;
  borrowers: Borrower[];
}
