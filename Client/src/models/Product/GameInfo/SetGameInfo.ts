export interface SetGameInfo {
  minAmountOfPlayers?: number;
  maxAmountOfPlayers?: number;
  timeOfGame?: string;
  ageLimit?: number;
  author?: string;
  composition?: string;
  genreIds?: number[];
  categoryIds?: number[];
}
