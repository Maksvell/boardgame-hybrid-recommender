import { ProductPhoto } from "./ProductPhoto";

export interface Product {
  id: number;
  name: string;
  price: number;
  rating: number;
  amountOfReviews: number;
  amountOfPlayers?: string;
  ageLimit?: string;
  mainPhoto?: ProductPhoto;
}
