import { GameFile } from "./GameFile/GameFile";

export interface GameInfo {
  id: number;
  amountOfPlayers?: string;
  timeOfGame?: string;
  ageLimit?: string;
  author?: string;
  composition?: string;
  gameFiles?: GameFile[];
  genres?: string[];
  categories?: string[];
  mechanics?: string[];
  weight?: number;
  yearPublished?: number;
  minPlayTime?: number;
  maxPlayTime?: number;
}
