import { UpdateGameInfo } from "./GameInfo/UpdateGameInfo";

export interface UpdateProduct {
  id: number;
  changes: Partial<{
    name: string;
    price: number;
    amount: number;
    description: string | null;
    publisher: string | null;
    productTypeId: number;
    addedThemeIds: number[];
    deletedThemeIds: number[];
    gameInfo: UpdateGameInfo | null;
  }>;
}