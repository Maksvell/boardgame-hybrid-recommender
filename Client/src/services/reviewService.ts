import { PaginationHeaders } from "../models/Common/PaginationHeader";
import { Review } from "../models/Review/Review";
import { ReviewParams } from "../models/Review/ReviewParams";
import { SetReview } from "../models/Review/SetReview";
import { apiClient } from "./apiClient";

export const reviewService = {
  async getReviewsForProduct(productId: number, params: ReviewParams) {
    const response = await apiClient.get<Review[]>(`/review/${productId}`, {
      params,
    });

    const paginationHeaders = response.headers["pagination"];
    const pagination: PaginationHeaders = paginationHeaders
      ? JSON.parse(paginationHeaders)
      : {
          currentPage: 1,
          itemsPerPage: 10,
          totalItems: 0,
          totalPages: 0,
        };

    return {
      reviews: response.data,
      pagination,
    };
  },

  addReview: async (review: SetReview) => {
    const formData = new FormData();
    formData.append("productId", review.productId.toString());
    formData.append("rating", review.rating.toString());

    if (review.text) {
      formData.append("text", review.text);
    }

    const response = await apiClient.post("/review", formData, {
      headers: {
        "Content-Type": "multipart/form-data",
      },
    });

    if (review.files && review.files.length > 0) {
      for (const file of review.files) {
        const photoFormData = new FormData();
        photoFormData.append("file", file);
        await apiClient.post(
          `/review/${response.data.id}/photo`,
          photoFormData,
          {
            headers: {
              "Content-Type": "multipart/form-data",
            },
          }
        );
      }
    }

    return response.data;
  },

  deleteReview: async (reviewId: number) => {
    const response = await apiClient.delete(`/review/${reviewId}`);
    return response.data;
  },

  addReaction: async (reviewId: number, isPositive: boolean) => {
    const response = await apiClient.put(`/review/${reviewId}/${isPositive}`);
    return response.data;
  },

  getUserReview: async (productId: number) => {
    const response = await apiClient.get<Review>(
      `/review/${productId}/reviewByUser`
    );
    return response.data;
  },

  updateReview: async (reviewId: number, review: SetReview) => {
    const formData = new FormData();
    formData.append("productId", review.productId.toString());

    if (review.rating !== undefined) {
      formData.append("rating", review.rating.toString());
    }

    if (review.text !== undefined) {
      formData.append("text", review.text);
    }

    const response = await apiClient.put(`/review/${reviewId}`, formData, {
      headers: {
        "Content-Type": "multipart/form-data",
      },
    });

    if (review.files && review.files.length > 0) {
      for (const file of review.files) {
        const photoFormData = new FormData();
        photoFormData.append("file", file);
        await apiClient.post(`/review/${reviewId}/photo`, photoFormData, {
          headers: {
            "Content-Type": "multipart/form-data",
          },
        });
      }
    }

    return response.data;
  },

  deleteReviewPhoto: async (reviewId: number, photoId: number) => {
    await apiClient.delete(`/review/${reviewId}/photo/${photoId}`);
  },

  deleteReviewAsMod: async (reviewId: number) => {
    await apiClient.delete(`/review/moderation/${reviewId}`);
  },
};
