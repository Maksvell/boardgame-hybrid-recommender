import { apiClient } from "./apiClient";

export const categoryGameService = {
  async addCategoryGame(categoryGame: { gameInfoId: number; categoryId: number }) {
    const response = await apiClient.post("/categoryGame", categoryGame);
    return response.data;
  },

  async deleteCategoryGame(categoryGame: { gameInfoId: number; categoryId: number }) {
    const response = await apiClient.put("/categoryGame/delete", categoryGame);
    return response.data;
  },
};
