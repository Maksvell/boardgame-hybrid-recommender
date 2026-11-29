import { apiClient } from "./apiClient";
import {
  RecommenderRefitResult,
  RecommenderStatus,
} from "../models/Recommender/RecommenderStatus";

export const recommenderService = {
  async getStatus(): Promise<RecommenderStatus> {
    const response = await apiClient.get<RecommenderStatus>("/recommender/status");
    return response.data;
  },

  async refit(): Promise<RecommenderRefitResult> {
    const response = await apiClient.post<RecommenderRefitResult>("/recommender/refit");
    return response.data;
  },
};
