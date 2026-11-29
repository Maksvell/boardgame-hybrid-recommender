import { PaginationHeaders } from "../models/Common/PaginationHeader";
import { apiClient } from "./apiClient";

export interface StockHistoryItem {
  id: number;
  userId: number;
  productId: number;
  title: string;
  description: string;
  date: string;
}

export const historyService = {
  async getHistory(pageNumber: number, pageSize: number) {
    const response = await apiClient.get<StockHistoryItem[]>("/history", {
      params: { pageNumber, pageSize },
    });

    const header = response.headers["pagination"];
    const pagination: PaginationHeaders = header
      ? JSON.parse(header)
      : { currentPage: 1, itemsPerPage: pageSize, totalItems: 0, totalPages: 0 };

    return { items: response.data, pagination };
  },
};
