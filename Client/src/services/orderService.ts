import { AxiosResponse } from "axios";
import { GetOrder } from "../models/Order/GetOrder";
import { SetOrder } from "../models/Order/SetOrder";
import { apiClient } from "./apiClient";

export const orderService = {
  async getOrders(
    pageNumber: number = 1,
    pageSize: number = 10
  ): Promise<AxiosResponse<GetOrder[]>> {
    const response = await apiClient.get("/order", {
      params: { pageNumber, pageSize },
    });
    return response;
  },

  async getOrdersModeration(
    pageNumber: number = 1,
    pageSize: number = 10
  ): Promise<AxiosResponse<GetOrder[]>> {
    const response = await apiClient.get("/order/moderation", {
      params: { pageNumber, pageSize },
    });
    return response;
  },

  async getOrderById(id: number): Promise<GetOrder> {
    const response = await apiClient.get(`/order/${id}`);
    return response.data;
  },

  async getOrderByIdModeration(id: number): Promise<GetOrder> {
    const response = await apiClient.get(`/order/moderation/${id}`);
    return response.data;
  },

  async updateOrderStatus(id: number, status: number): Promise<void> {
    await apiClient.put(`/order/${id}`, {status});
  },

  async createOrder(orderDto: SetOrder): Promise<void> {
    await apiClient.post("/order", orderDto);
  },

  async deleteOrder(id: number): Promise<void> {
    await apiClient.delete(`/order/${id}`);
  },

  async checkout(orderDto: GetOrder) {
    const response = await apiClient.post(
      "/checkout/checkout-session",
      orderDto
    );
    return response.data.url;
  },

  // після повернення зі Stripe сервер перевіряє сесію і позначає замовлення оплаченим
  async confirmPayment(sessionId: string): Promise<number> {
    const response = await apiClient.post(
      `/checkout/confirm/${encodeURIComponent(sessionId)}`
    );
    return response.data.orderId;
  },

  async getReceipt(id: number) {
    const response = await apiClient.get(`/order/receipt/${id}`, {
      responseType: "arraybuffer",
    });
    return response.data;
  },

  async sendReceipt(id: number) {
    await apiClient.get(`/order/receipt/${id}/email`);
  },
};
