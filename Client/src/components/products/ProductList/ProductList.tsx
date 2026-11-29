import { useState, useEffect } from "react";
import { useNavigate, useSearchParams } from "react-router-dom";
import {
  Container,
  CircularProgress,
  Box,
  SelectChangeEvent,
} from "@mui/material";
import { useSelector } from "react-redux";
import { Product } from "../../../models/Product/Product";
import { ProductParams } from "../../../models/Product/ProductParams";
import { categoryService } from "../../../services/categoryService";
import { genreService } from "../../../services/genreService";
import { productService } from "../../../services/productService";
import { productTypeService } from "../../../services/productTypeService";
import { themeService } from "../../../services/themeService";
import { RootState } from "../../../store/store";
import { FilterDrawer } from "./FilterDrawer";
import { ProductPagination } from "./Pagination";
import { ProductCard } from "./ProductCard";
import { ProductGrid } from "./ProductGrid";
import { ProductListHeader } from "./ProductListHeader";
import { productList } from "./productListStyles";
import { getErrorMessage } from "../../../utils/errorHandling";
import { ProductCarousel } from "../ProductCarousel/ProductCarousel";
import { useRecentlyViewed } from "../../../hooks/useProductCarousels";

export const ProductList: React.FC = () => {
  const navigate = useNavigate();
  const { user, isAuthenticated } = useSelector(
    (state: RootState) => state.auth
  );

  //#region Initial Filters
  const [searchParams, setSearchParams] = useSearchParams();
  const getInitialFilters = () => {
    const typeNames =
      searchParams.get("typeNames")?.split(",").filter(Boolean) || [];
    const themeNames =
      searchParams.get("themeNames")?.split(",").filter(Boolean) || [];
    const genreNames =
      searchParams.get("genreNames")?.split(",").filter(Boolean) || [];
    const categoryNames =
      searchParams.get("categoryNames")?.split(",").filter(Boolean) || [];
    const mechanicNames =
      searchParams.get("mechanicNames")?.split(",").filter(Boolean) || [];
    const publisher = searchParams.get("publisher");
    const author = searchParams.get("author");
    const search = searchParams.get("search") || "";
    const orderBy = searchParams.get("orderBy") || "";
    const minPrice = Number(searchParams.get("minPrice")) || 0;
    const maxPrice = Number(searchParams.get("maxPrice")) || 1000;
    const minAge = Number(searchParams.get("minAge")) || 0;
    const maxAge = Number(searchParams.get("maxAge")) || 18;
    const minPlayers = Number(searchParams.get("minAmountOfPlayers")) || 1;
    const maxPlayers = Number(searchParams.get("maxAmountOfPlayers")) || 8;
    const pageNumber = Number(searchParams.get("pageNumber")) || 1;
    const pageSize = Number(searchParams.get("pageSize")) || 10;

    return {
      typeNames,
      themeNames,
      genreNames,
      categoryNames,
      mechanicNames,
      publisher,
      author,
      search,
      orderBy,
      minPrice,
      maxPrice,
      minAge,
      maxAge,
      minPlayers,
      maxPlayers,
      pageNumber,
      pageSize,
    };
  };
  const initialFilters = getInitialFilters();
  //#endregion

  //#region States
  const [products, setProducts] = useState<Product[]>([]);
  const [recommendedProducts, setRecommendedProducts] = useState<Product[]>([]);
  const [types, setTypes] = useState<string[]>([]);
  const [themes, setThemes] = useState<string[]>([]);
  const [genres, setGenres] = useState<string[]>([]);
  const [categories, setCategories] = useState<string[]>([]);

  const [params, setParams] = useState<ProductParams>({
    pageNumber: initialFilters.pageNumber,
    pageSize: initialFilters.pageSize,
    inStock: true,
    orderBy: initialFilters.orderBy,
    search: initialFilters.search,
    typeNames: initialFilters.typeNames,
    themeNames: initialFilters.themeNames,
    genreNames: initialFilters.genreNames,
    categoryNames: initialFilters.categoryNames,
    mechanicNames: initialFilters.mechanicNames,
    minPrice: initialFilters.minPrice,
    maxPrice: initialFilters.maxPrice,
    minAge: initialFilters.minAge,
    maxAge: initialFilters.maxAge,
    minAmountOfPlayers: initialFilters.minPlayers,
    maxAmountOfPlayers: initialFilters.maxPlayers,
  });
  const [pagination, setPagination] = useState({
    currentPage: initialFilters.pageNumber,
    totalPages: 1,
    pageSize: 10,
    totalCount: 0,
  });

  const [loading, setLoading] = useState(true);
  const [filterOptionsLoading, setFilterOptionsLoading] = useState(true);

  const [isFilterDrawerOpen, setIsFilterDrawerOpen] = useState(false);
  const [searchVal, setSearchVal] = useState(initialFilters.search);
  const [debouncedSearchVal, setDebouncedSearchVal] = useState(initialFilters.search);
  const [priceRange, setPriceRange] = useState<number[]>([initialFilters.minPrice, initialFilters.maxPrice]);
  const [ageRange, setAgeRange] = useState<number[]>([initialFilters.minAge, initialFilters.maxAge]);
  const [playerCountRange, setPlayerCountRange] = useState<number[]>([initialFilters.minPlayers, initialFilters.maxPlayers]);
  const [selectedTypes, setSelectedTypes] = useState<string[]>(initialFilters.typeNames);
  const [selectedThemes, setSelectedThemes] = useState<string[]>(initialFilters.themeNames);
  const [selectedGenres, setSelectedGenres] = useState<string[]>(initialFilters.genreNames);
  const [selectedCategories, setSelectedCategories] = useState<string[]>(initialFilters.categoryNames);
  //#endregion

  //#region Effects
  useEffect(() => {
    const filtersFromURL = getInitialFilters();
    setParams((prev) => ({
      ...prev,
      ...filtersFromURL,
    }));
    
    // Update local filter states to match URL params
    setSearchVal(filtersFromURL.search);
    setDebouncedSearchVal(filtersFromURL.search);
    setPriceRange([filtersFromURL.minPrice, filtersFromURL.maxPrice]);
    setAgeRange([filtersFromURL.minAge, filtersFromURL.maxAge]);
    setPlayerCountRange([filtersFromURL.minPlayers, filtersFromURL.maxPlayers]);
    setSelectedTypes(filtersFromURL.typeNames);
    setSelectedThemes(filtersFromURL.themeNames);
    setSelectedGenres(filtersFromURL.genreNames);
    setSelectedCategories(filtersFromURL.categoryNames);
  }, [searchParams]);

  useEffect(() => {
    const newSearchParams = new URLSearchParams();

    if (params.pageNumber !== 1 && params.pageNumber !== undefined)
      newSearchParams.set("pageNumber", params.pageNumber.toString());
    if (params.pageSize !== 10)
      newSearchParams.set("pageSize", params.pageSize!.toString());
    if (params.search) newSearchParams.set("search", params.search);
    if (params.orderBy) newSearchParams.set("orderBy", params.orderBy);
    if (params.typeNames?.length)
      newSearchParams.set("typeNames", params.typeNames.join(","));
    if (params.themeNames?.length)
      newSearchParams.set("themeNames", params.themeNames.join(","));
    if (params.genreNames?.length)
      newSearchParams.set("genreNames", params.genreNames.join(","));
    if (params.categoryNames?.length)
      newSearchParams.set("categoryNames", params.categoryNames.join(","));
    if (params.mechanicNames?.length)
      newSearchParams.set("mechanicNames", params.mechanicNames.join(","));
    if (params.minPrice !== 0 && params.minPrice !== undefined)
      newSearchParams.set("minPrice", params.minPrice.toString());
    if (params.maxPrice !== 1000 && params.maxPrice !== undefined)
      newSearchParams.set("maxPrice", params.maxPrice.toString());
    if (params.minAge !== 0 && params.minAge !== undefined)
      newSearchParams.set("minAge", params.minAge.toString());
    if (params.maxAge !== 18 && params.maxAge !== undefined)
      newSearchParams.set("maxAge", params.maxAge.toString());
    if (
      params.minAmountOfPlayers !== 1 &&
      params.minAmountOfPlayers !== undefined
    )
      newSearchParams.set(
        "minAmountOfPlayers",
        params.minAmountOfPlayers.toString()
      );
    if (
      params.maxAmountOfPlayers !== 8 &&
      params.maxAmountOfPlayers !== undefined
    )
      newSearchParams.set(
        "maxAmountOfPlayers",
        params.maxAmountOfPlayers.toString()
      );

    setSearchParams(newSearchParams);
  }, [params, setSearchParams]);

  // FIXED: Added params to dependency array
  useEffect(() => {
    const fetchProductsAndRecommendations = async () => {
      try {
        setLoading(true);

        let recommendationsData: Product[] = [];
        if (
          isAuthenticated &&
          params.pageNumber === 1 &&
          !params.search &&
          !params.typeNames?.length &&
          !params.themeNames?.length &&
          !params.genreNames?.length &&
          !params.categoryNames?.length &&
          !params.mechanicNames?.length
        ) {
          try {
            recommendationsData =
              (await productService.getRecommendations()) || [];
          } catch (error) {
            console.log(getErrorMessage(error));
          }
          setRecommendedProducts(recommendationsData);
        } else {
          setRecommendedProducts([]);
        }

        const response = await productService.getProducts(params);

        const recommendedIds = recommendationsData.map((p) => p.id);
        const filteredProducts = response.items.filter(
          (p) => !recommendedIds.includes(p.id)
        );

        if (recommendationsData.length > 0) {
          setProducts([...recommendationsData, ...filteredProducts]);
        } else {
          setProducts(response.items || []);
        }

        setPagination({
          currentPage: response.currentPage || 1,
          totalPages: response.totalPages || 1,
          pageSize: response.pageSize || 10,
          totalCount: response.totalCount || 0,
        });
      } catch (error) {
        console.error("Failed to fetch products", error);
        setProducts([]);
      } finally {
        setLoading(false);
      }
    };

    fetchProductsAndRecommendations();
  }, [params, isAuthenticated]); // FIXED: Added dependency array with params and isAuthenticated

  useEffect(() => {
    const fetchFilterOptions = async () => {
      try {
        setFilterOptionsLoading(true);
        const [
          productTypesResponse,
          themesResponse,
          genresResponse,
          categoriesResponse,
        ] = await Promise.all([
          productTypeService.getProductTypes(),
          themeService.getThemes(),
          genreService.getGenres(),
          categoryService.getCategories(),
        ]);

        setTypes(productTypesResponse.map((pt) => pt.name));
        setThemes(themesResponse.map((t) => t.name));
        setGenres(genresResponse.map((g) => g.name));
        setCategories(categoriesResponse.map((c) => c.name));
      } catch (error) {
        console.error("Failed to fetch filter options:", error);
      } finally {
        setFilterOptionsLoading(false);
      }
    };

    fetchFilterOptions();
  }, []);

  useEffect(() => {
    const timeout = setTimeout(() => {
      setDebouncedSearchVal(searchVal);
    }, 800);

    return () => clearTimeout(timeout);
  }, [searchVal]);

  useEffect(() => {
    setParams((prev) => ({
      ...prev,
      search: debouncedSearchVal,
      pageNumber: 1,
    }));
  }, [debouncedSearchVal]);
  //#endregion

  //#region Handle Filters
  const handlePageChange = (
    _event: React.ChangeEvent<unknown>,
    newPage: number
  ) => {
    setParams((prev) => ({ ...prev, pageNumber: newPage }));
    window.scrollTo({ top: 0, behavior: "smooth" });
  };

  const handlePageSizeChange = (event: SelectChangeEvent<number>) => {
    const newPageSize = Number(event.target.value);
    setParams((prev) => ({
      ...prev,
      pageSize: newPageSize,
      pageNumber: 1,
    }));
  };

  const handleOrderByChange = (event: SelectChangeEvent) => {
    setParams((prev) => ({
      ...prev,
      orderBy: event.target.value,
      pageNumber: 1,
    }));
  };

  const handleSearchChange = (event: React.ChangeEvent<HTMLInputElement>) => {
    setSearchVal(event.target.value);
  };

  const handleFilterChange = (updates: Partial<ProductParams>) => {
    setParams((prev) => ({
      ...prev,
      ...updates,
      pageNumber: 1,
    }));
  };

  const handlePriceRangeChange = (
    _event: Event,
    newValue: number | number[]
  ) => {
    setPriceRange(newValue as number[]);
  };

  const handleAgeRangeChange = (_event: Event, newValue: number | number[]) => {
    setAgeRange(newValue as number[]);
  };

  const handlePlayerCountRangeChange = (
    _event: Event,
    newValue: number | number[]
  ) => {
    setPlayerCountRange(newValue as number[]);
  };

  const handleTypeChange = (type: string) => {
    setSelectedTypes((prev) =>
      prev.includes(type) ? prev.filter((t) => t !== type) : [...prev, type]
    );
  };

  const handleThemeChange = (theme: string) => {
    setSelectedThemes((prev) =>
      prev.includes(theme) ? prev.filter((t) => t !== theme) : [...prev, theme]
    );
  };

  const handleGenreChange = (genre: string) => {
    setSelectedGenres((prev) =>
      prev.includes(genre) ? prev.filter((g) => g !== genre) : [...prev, genre]
    );
  };

  const handleCategoryChange = (category: string) => {
    setSelectedCategories((prev) =>
      prev.includes(category)
        ? prev.filter((c) => c !== category)
        : [...prev, category]
    );
  };

  const applyFilters = () => {
    handleFilterChange({
      minPrice: priceRange[0],
      maxPrice: priceRange[1],
      minAge: ageRange[0],
      maxAge: ageRange[1],
      minAmountOfPlayers: playerCountRange[0],
      maxAmountOfPlayers: playerCountRange[1],
      typeNames: selectedTypes,
      themeNames: selectedThemes,
      genreNames: selectedGenres,
      categoryNames: selectedCategories,
    });
    setIsFilterDrawerOpen(false);
  };

  const resetFilters = () => {
    setPriceRange([0, 1000]);
    setAgeRange([0, 18]);
    setPlayerCountRange([1, 8]);
    setSelectedTypes([]);
    setSelectedThemes([]);
    setSelectedGenres([]);
    setSelectedCategories([]);
    setParams((prev) => ({
      pageNumber: 1,
      pageSize: prev.pageSize,
      inStock: prev.inStock,
      orderBy: prev.orderBy,
      search: prev.search,
    }));
    setIsFilterDrawerOpen(false);
  };

  // FIXED: Updated to use current params instead of local filter states
  const getActiveFiltersCount = () => {
    let count = 0;
    if ((params.minPrice || 0) > 0 || (params.maxPrice || 1000) < 1000) count++;
    if ((params.minAge || 0) > 0 || (params.maxAge || 18) < 18) count++;
    if ((params.minAmountOfPlayers || 1) > 1 || (params.maxAmountOfPlayers || 8) < 8) count++;
    count += (params.typeNames?.length || 0);
    count += (params.themeNames?.length || 0);
    count += (params.genreNames?.length || 0);
    count += (params.categoryNames?.length || 0);
    count += (params.mechanicNames?.length || 0);
    return count;
  };

  const handleAddClick = () => {
    navigate(`/product/add`);
  };
  //#endregion

  const showRecentlyViewed =
    isAuthenticated &&
    params.pageNumber === 1 &&
    !params.search &&
    !params.typeNames?.length &&
    !params.themeNames?.length &&
    !params.genreNames?.length &&
    !params.categoryNames?.length &&
    !params.mechanicNames?.length;
  const recentlyViewed = useRecentlyViewed(showRecentlyViewed, { limit: 12 });

  //#region Loading
  if (loading && (!products || products.length === 0)) {
    return (
      <Box sx={productList.loadingContainer}>
        <CircularProgress />
      </Box>
    );
  }
  //#endregion

  //#region Component
  return (
    <Container maxWidth="lg" sx={{ py: 4 }}>
      <ProductListHeader
        searchVal={searchVal}
        orderBy={params.orderBy || ""}
        user={user}
        activeFiltersCount={getActiveFiltersCount()}
        onSearchChange={handleSearchChange}
        onOrderByChange={handleOrderByChange}
        onFilterClick={() => setIsFilterDrawerOpen(true)}
        onAddClick={handleAddClick}
      />

      <FilterDrawer
        open={isFilterDrawerOpen}
        onClose={() => setIsFilterDrawerOpen(false)}
        filters={{
          priceRange,
          ageRange,
          playerCountRange,
          selectedTypes,
          selectedThemes,
          selectedGenres,
          selectedCategories,
        }}
        options={{
          types,
          themes,
          genres,
          categories,
        }}
        onFilterChange={{
          onPriceRangeChange: handlePriceRangeChange,
          onAgeRangeChange: handleAgeRangeChange,
          onPlayerCountRangeChange: handlePlayerCountRangeChange,
          onTypeChange: handleTypeChange,
          onThemeChange: handleThemeChange,
          onGenreChange: handleGenreChange,
          onCategoryChange: handleCategoryChange,
        }}
        onApplyFilters={applyFilters}
        onResetFilters={resetFilters}
        isLoading={filterOptionsLoading}
      />

      {showRecentlyViewed && (
        <ProductCarousel
          title="Recently viewed"
          products={recentlyViewed.products}
          loading={recentlyViewed.loading && recentlyViewed.products.length === 0}
        />
      )}

      <ProductGrid
        products={products}
        ProductCard={ProductCard}
        recommendedProducts={
          recommendedProducts.length > 0 && params.pageNumber === 1
        }
      />

      <ProductPagination
        currentPage={pagination.currentPage}
        pageSize={pagination.pageSize}
        totalCount={pagination.totalCount}
        totalPages={pagination.totalPages}
        onPageChange={handlePageChange}
        onPageSizeChange={handlePageSizeChange}
      />
    </Container>
  );
  //#endregion
};