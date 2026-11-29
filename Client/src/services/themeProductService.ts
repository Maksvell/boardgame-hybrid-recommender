import { apiClient } from "./apiClient";

export const themeProductService = {
  async addThemeProduct(themeProduct: { productId: number; themeId: number }) {
    const response = await apiClient.post("/themeProduct", themeProduct);
    return response.data;
  },

  async deleteThemeProduct(themeProduct: {
    productId: number;
    themeId: number;
  }) {
    const response = await apiClient.put("/themeProduct/delete", themeProduct);
    return response.data;
  },
};
