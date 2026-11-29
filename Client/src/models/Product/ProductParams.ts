export interface ProductParams {
  pageNumber?: number;
  pageSize?: number;
  minPrice?: number;
  maxPrice?: number;
  minAmountOfPlayers?: number;
  maxAmountOfPlayers?: number;
  minAge?: number;
  maxAge?: number;
  orderBy?: string;
  inStock?: boolean;
  search?: string;
  typeNames?: string[];
  themeNames?: string[];
  genreNames?: string[];
  categoryNames?: string[];
  mechanicNames?: string[];
}
