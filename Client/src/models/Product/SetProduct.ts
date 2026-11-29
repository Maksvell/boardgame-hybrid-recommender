import { SetGameInfo } from "./GameInfo/SetGameInfo";

export interface SetProduct {
  name: string;
  price: number;
  amount: number;
  description?: string;
  publisher?: string;
  productTypeId: number;
  themeIds?: number[];
  gameInfo?: SetGameInfo | null;
}
