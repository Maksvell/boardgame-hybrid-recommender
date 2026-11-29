import { useState, useEffect } from "react";
import { productTypeService } from "../../services/productTypeService";
import { themeService } from "../../services/themeService";
import { categoryService } from "../../services/categoryService";
import { genreService } from "../../services/genreService";
import { productService } from "../../services/productService";
import { GetProductType } from "../../models/Product/ProductType/GetProductType";
import { GetTheme } from "../../models/Product/Theme/GetTheme";
import { GetCategory } from "../../models/Product/GameInfo/Category/GetCategory";
import { GetGenre } from "../../models/Product/GameInfo/Genre/GetGenre";
import { ProductInfo } from "../../models/Product/ProductInfo";

export const useProductData = (productId: number) => {
  const [productLoading, setLoading] = useState(true);
  const [productTypes, setProductTypes] = useState<GetProductType[]>([]);
  const [themes, setThemes] = useState<GetTheme[]>([]);
  const [categories, setCategories] = useState<GetCategory[]>([]);
  const [genres, setGenres] = useState<GetGenre[]>([]);
  const [productData, setProductData] = useState<ProductInfo | null>(null);

  useEffect(() => {
    const fetchInitialData = async () => {
      try {
        const [
          productTypesData,
          themesData,
          categoriesData,
          genresData,
          productDetails,
        ] = await Promise.all([
          productTypeService.getProductTypes(),
          themeService.getThemes(),
          categoryService.getCategories(),
          genreService.getGenres(),
          productService.getProductById(productId),
        ]);

        setProductTypes(productTypesData);
        setThemes(themesData);
        setCategories(categoriesData);
        setGenres(genresData);
        setProductData(productDetails);
      } catch (error) {
        console.error("Error fetching data:", error);
      } finally {
        setLoading(false);
      }
    };

    fetchInitialData();
  }, [productId]);

  return {
    productLoading,
    productTypes,
    themes,
    categories,
    genres,
    productData,
    setProductData,
  };
};
