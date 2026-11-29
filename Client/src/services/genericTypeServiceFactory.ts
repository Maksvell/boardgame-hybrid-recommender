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
    async getItems(params?: PaginationParams): Promise<G[]> {
      if (params) {
        const response = await apiClient.get<G[]>(`/${endpoint}`, { params });
        return response.data;
      }

      // без параметрів повертаємо весь довідник: сервер віддає не більше 50 записів на сторінку
      const pageSize = 50;
      const items: G[] = [];
      for (let pageNumber = 1; ; pageNumber++) {
        const response = await apiClient.get<G[]>(`/${endpoint}`, {
          params: { pageNumber, pageSize },
        });
        items.push(...response.data);
        if (response.data.length < pageSize) break;
      }
      return items;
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
