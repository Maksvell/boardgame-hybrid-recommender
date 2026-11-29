import { apiClient } from "./apiClient";

export const genreGameService = {
  async addGenreGame(genreGame: { gameInfoId: number; genreId: number }) {
    const response = await apiClient.post("/genreGame", genreGame);
    return response.data;
  },

  async deleteGenreGame(genreGame: { gameInfoId: number; genreId: number }) {
    const response = await apiClient.put("/genreGame/delete", genreGame);
    return response.data;
  },
};
