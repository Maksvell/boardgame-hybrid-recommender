export interface UpdateGameInfo {
  id?: number;
  changes: Partial<{
    minAmountOfPlayers: number;
    maxAmountOfPlayers: number;
    timeOfGame: string | null;
    ageLimit: number;
    author: string | null;
    composition: string | null;
    addedGenreIds: number[];
    deletedGenreIds: number[];
    addedCategoryIds: number[];
    deletedCategoryIds: number[];
  }>;
}
