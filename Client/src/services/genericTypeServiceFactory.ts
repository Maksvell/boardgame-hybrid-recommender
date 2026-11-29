import { PaginationParams } from "../models/Common/PaginationParams";
import { apiClient } from "./apiClient";

interface GetItem {
  id: number;
  name: string;
  [key: string]: any;
}

interface SetItem {
  name: string;
  [key: string]: any;
}

export function createGenericService<G extends GetItem, S extends SetItem>(
  endpoint: string
) {
  return {
    async getItems(
      params: PaginationParams = { pageNumber: 1, pageSize: 20 }
    ): Promise<G[]> {
      const response = await apiClient.get<G[]>(`/${endpoint}`, { params });
      return response.data;
    },

    async getItemById(id: number): Promise<G> {
      const response = await apiClient.get<G>(`/${endpoint}/${id}`);
      return response.data;
    },

    async addItem(data: S): Promise<void> {
      await apiClient.post(`/${endpoint}`, data);
    },

    async updateItem(id: number, data: S): Promise<void> {
      await apiClient.put(`/${endpoint}/${id}`, data);
    },

    async deleteItem(id: number): Promise<void> {
      await apiClient.delete(`/${endpoint}/${id}`);
    },
  };
}
