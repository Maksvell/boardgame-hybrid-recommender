import { GameInfo } from "./GameInfo/GameInfo";
import { ProductPhoto } from "./ProductPhoto";

export interface ProductInfo {
  id: number;
  productType: string;
  name: string;
  price: number;
  amount: number;
  description?: string;
  publisher?: string;
  rating: number;
  amountOfReviews: number;
  isActive: boolean;
  themes?: string[];
  photos?: ProductPhoto[];
  gameInfo?: GameInfo;
}
