export interface RecommenderStatus {
  source: string;
  defaultModel?: string;
  fittedAt?: string;
  refitting: boolean;
  lastRefitError?: string | null;
  items: number;
  users: number;
  interactions: number;
  models: string[];
}

export interface RecommenderRefitResult {
  started: boolean;
  message: string;
}
