import { PagedList } from "../models/Common/PagedList";
import { Product } from "../models/Product/Product";
import { ProductParams } from "../models/Product/ProductParams";
import { ProductView } from "../models/Product/ProductView";
import { SetProduct } from "../models/Product/SetProduct";
import { UpdateProduct } from "../models/Product/UpdateProduct";
import { apiClient } from "./apiClient";
import { categoryGameService } from "./categoryGameService";
import { genreGameService } from "./genreGameService";
import { themeProductService } from "./themeProductService";

export const productService = {
  async getProducts(params: ProductParams = {}) {
    const cleanParams = {
      ...params,
      typeNames: params.typeNames?.length ? params.typeNames : undefined,
      themeNames: params.themeNames?.length ? params.themeNames : undefined,
      genreNames: params.genreNames?.length ? params.genreNames : undefined,
      categoryNames: params.categoryNames?.length
        ? params.categoryNames
        : undefined,
      mechanicNames: params.mechanicNames?.length
        ? params.mechanicNames
        : undefined,
      minPrice: params.minPrice !== 0 ? params.minPrice : undefined,
      maxPrice: params.maxPrice !== 1000 ? params.maxPrice : undefined,
      minAge: params.minAge !== 0 ? params.minAge : undefined,
      maxAge: params.maxAge !== 18 ? params.maxAge : undefined,
      minAmountOfPlayers:
        params.minAmountOfPlayers !== 1 ? params.minAmountOfPlayers : undefined,
      maxAmountOfPlayers:
        params.maxAmountOfPlayers !== 8 ? params.maxAmountOfPlayers : undefined,
      search: params.search?.trim() || undefined,
      orderBy: params.orderBy || undefined,
    };

    const filteredParams = Object.fromEntries(
      Object.entries(cleanParams).filter(([_, value]) => value !== undefined)
    );

    const response = await apiClient.post<PagedList<Product>>(
      "/product/get",
      filteredParams
    );
    return response.data;
  },

  async getRecommendations(
    params: { limit?: number; players?: number; age?: number } = {}
  ): Promise<Product[]> {
    const response = await apiClient.get<Product[]>(`/product/recommendation`, {
      params,
    });
    return response.data;
  },

  async getSimilarProducts(productId: number, limit = 10): Promise<Product[]> {
    const response = await apiClient.get<Product[]>(
      `/product/${productId}/similar`,
      { params: { limit } }
    );
    return response.data;
  },

  async getRecentlyViewed(limit = 10): Promise<ProductView[]> {
    const response = await apiClient.get<ProductView[]>(`/product/viewed`, {
      params: { limit },
    });
    return response.data;
  },

  async getProductById(id: number) {
    const response = await apiClient.get(`/product/${id}`);
    return response.data;
  },

  async addProduct(product: SetProduct) {
    const response = await apiClient.post("/product", product);
    return response.data;
  },

  async updateProduct(updateData: UpdateProduct): Promise<void> {
    try {
      const { id, changes } = updateData;

      const payload: any = { ...changes };

      if (changes.gameInfo) {
        const { id: gameInfoId, changes: gameInfoChanges } = changes.gameInfo;

        payload.gameInfo = {
          id: gameInfoId,
          ...gameInfoChanges,
        };
      }

      console.log(payload);

      if (Object.keys(changes).length > 0) {
        await apiClient.put(`/product/${id}`, payload);
      }

      const { addedThemeIds = [], deletedThemeIds = [] } = changes;

      await Promise.all([
        ...addedThemeIds.map((themeId) =>
          themeProductService.addThemeProduct({
            productId: id,
            themeId,
          })
        ),
        ...deletedThemeIds.map((themeId) =>
          themeProductService.deleteThemeProduct({
            productId: id,
            themeId,
          })
        ),
      ]);

      if (changes.gameInfo?.id && changes.gameInfo.changes) {
        const gameInfoId = changes.gameInfo.id;
        const {
          addedCategoryIds = [],
          deletedCategoryIds = [],
          addedGenreIds = [],
          deletedGenreIds = [],
        } = changes.gameInfo.changes;

        await Promise.all([
          ...addedCategoryIds.map((categoryId) =>
            categoryGameService.addCategoryGame({
              gameInfoId,
              categoryId,
            })
          ),
          ...deletedCategoryIds.map((categoryId) =>
            categoryGameService.deleteCategoryGame({
              gameInfoId,
              categoryId,
            })
          ),

          ...addedGenreIds.map((genreId) =>
            genreGameService.addGenreGame({
              gameInfoId,
              genreId,
            })
          ),
          ...deletedGenreIds.map((genreId) =>
            genreGameService.deleteGenreGame({
              gameInfoId,
              genreId,
            })
          ),
        ]);
      }
    } catch (error) {
      console.error("Error in updateProduct:", error);
      throw new Error("Failed to update product and its relationships");
    }
  },

  async deleteProductById(productId: number) {
    const response = await apiClient.delete(`product/${productId}`);
    return response.data;
  },

  // вилучені з продажу товари: перегляд і повернення (модератор), остаточне видалення (адміністратор)
  async getWithdrawnProducts(params: ProductParams = {}) {
    // сервер повертає масив товарів, а дані про сторінки – у заголовку Pagination
    const response = await apiClient.post<Product[]>("/product/deleted", {
      pageNumber: params.pageNumber,
      pageSize: params.pageSize,
      search: params.search?.trim() || undefined,
    });
    const header = response.headers["pagination"];
    const pagination = header ? JSON.parse(header) : null;
    return {
      items: response.data,
      totalPages: pagination?.totalPages ?? 1,
    };
  },

  async restoreProduct(productId: number) {
    await apiClient.put(`/product/deleted/${productId}`);
  },

  async deleteProductPermanently(productId: number) {
    await apiClient.delete(`/product/deleted/${productId}`);
  },

  async addPhoto(productId: number, file: File) {
    const formData = new FormData();
    formData.append("file", file);
    const response = await apiClient.post(
      `/product/${productId}/photo`,
      formData,
      {
        headers: {
          "Content-Type": "multipart/form-data",
        },
      }
    );
    return response.data;
  },

  async setMainPhoto(productId: number, photoId: number) {
    const response = await apiClient.put(
      `/product/${productId}/set-main-photo/${photoId}`
    );
    return response.data;
  },

  async deletePhoto(productId: number, photoId: number) {
    const response = await apiClient.delete(
      `/product/${productId}/photo/${photoId}`
    );
    return response.data;
  },

  async addFile(
    productId: number,
    fileDto: { name: string; file: File | null }
  ) {
    const formData = new FormData();
    formData.append("name", fileDto.name);
    if (fileDto.file) {
      formData.append("file", fileDto.file);
    }

    const response = await apiClient.post(
      `/product/${productId}/file`,
      formData,
      {
        headers: {
          "Content-Type": "multipart/form-data",
        },
      }
    );
    return response.data;
  },

  async deleteFile(productId: number, fileId: number) {
    const response = await apiClient.delete(
      `/product/${productId}/file/${fileId}`
    );
    return response.data;
  },
};
