import { PaginationParams } from "../models/Common/PaginationParams";
import { GetProductType } from "../models/Product/ProductType/GetProductType";
import { apiClient } from "./apiClient";

export const productTypeService = {
  async getProductTypes(
    params: PaginationParams = { pageNumber: 1, pageSize: 20 }
  ) {
    const response = await apiClient.get<GetProductType[]>("/productType", {
      params,
    });
    return response.data;
  },

  async getProductTypeById(id: number) {
    const response = await apiClient.get<GetProductType>(`/productType/${id}`);
    return response.data;
  },
};
