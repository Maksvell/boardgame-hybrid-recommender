import { createSlice, createAsyncThunk } from "@reduxjs/toolkit";
import { reviewService } from "../services/reviewService";
import { Review } from "../models/Review/Review";
import { SetReview } from "../models/Review/SetReview";
import { RootState } from "./store";
import { isModerator } from "../utils/isModerator";

interface ReviewState {
  reviews: Review[];
  currentPage: number;
  totalPages: number;
  totalItems: number;
  isLoading: boolean;
  error: string | null;
  addReviewLoading: boolean;
  addReviewError: string | null;
  userReview: Review | null;
  updateReviewLoading: boolean;
  updateReviewError: string | null;
}

const initialState: ReviewState = {
  reviews: [],
  currentPage: 1,
  totalPages: 0,
  totalItems: 0,
  isLoading: false,
  error: null,
  addReviewLoading: false,
  addReviewError: null,
  userReview: null,
  updateReviewLoading: false,
  updateReviewError: null,
};

const updateReviewReactionState = (
  review: Review | null,
  isPositive: boolean
): Review | null => {
  if (!review) return null;

  const oldReaction = review.currentUserReaction;
  let numOfPositiveReactions = review.numOfPositiveReactions;
  let numOfNegativeReactions = review.numOfNegativeReactions;
  let currentUserReaction = review.currentUserReaction;

  if (oldReaction === isPositive) {
    if (isPositive) {
      numOfPositiveReactions--;
    } else {
      numOfNegativeReactions--;
    }
    currentUserReaction = null;
  } else {
    if (isPositive) {
      numOfPositiveReactions++;
      if (oldReaction === false) {
        numOfNegativeReactions--;
      }
    } else {
      numOfNegativeReactions++;
      if (oldReaction === true) {
        numOfPositiveReactions--;
      }
    }
    currentUserReaction = isPositive;
  }

  return {
    ...review,
    numOfPositiveReactions,
    numOfNegativeReactions,
    currentUserReaction,
  };
};

export const fetchProductReviews = createAsyncThunk(
  "reviews/fetchProductReviews",
  async (
    {
      productId,
      params,
    }: {
      productId: number;
      params: {
        pageNumber: number;
        pageSize: number;
        withText: boolean;
        orderBy?: string;
      };
    },
    { rejectWithValue }
  ) => {
    try {
      const result = await reviewService.getReviewsForProduct(
        productId,
        params
      );
      return {
        reviews: result.reviews,
        pagination: result.pagination,
      };
    } catch (error: any) {
      return rejectWithValue(error.response?.data || "Failed to fetch reviews");
    }
  }
);

export const addProductReview = createAsyncThunk(
  "reviews/addProductReview",
  async (review: SetReview, { rejectWithValue }) => {
    try {
      await reviewService.addReview(review);
      return true;
    } catch (error: any) {
      return rejectWithValue(error.response?.data || "Failed to add review");
    }
  }
);

export const deleteProductReview = createAsyncThunk(
  "reviews/deleteProductReview",
  async (reviewId: number, { rejectWithValue, getState }) => {
    try {
      const state = getState() as RootState;
      const { user } = state.auth;
      if (user && isModerator(user)) {
        await reviewService.deleteReviewAsMod(reviewId);
      } else {
        await reviewService.deleteReview(reviewId);
      }
      return reviewId;
    } catch (error: any) {
      return rejectWithValue(error.response?.data || "Failed to delete review");
    }
  }
);

export const fetchUserReview = createAsyncThunk(
  "reviews/fetchUserReview",
  async (productId: number, { rejectWithValue }) => {
    try {
      const review = await reviewService.getUserReview(productId);
      return review;
    } catch (error: any) {
      return rejectWithValue(
        error.response?.data || "Failed to fetch user review"
      );
    }
  }
);

export const addReviewReaction = createAsyncThunk(
  "reviews/addReviewReaction",
  async (
    { reviewId, isPositive }: { reviewId: number; isPositive: boolean },
    { rejectWithValue }
  ) => {
    try {
      await reviewService.addReaction(reviewId, isPositive);
      return { reviewId, isPositive };
    } catch (error: any) {
      return rejectWithValue(error.response?.data || "Failed to add reaction");
    }
  }
);

export const updateProductReview = createAsyncThunk(
  "reviews/updateProductReview",
  async (
    { reviewId, review }: { reviewId: number; review: SetReview },
    { rejectWithValue }
  ) => {
    try {
      await reviewService.updateReview(reviewId, review);
      return { reviewId, ...review };
    } catch (error: any) {
      return rejectWithValue(error.response?.data || "Failed to update review");
    }
  }
);

export const deleteReviewPhoto = createAsyncThunk(
  "reviews/deleteReviewPhoto",
  async (
    { reviewId, photoId }: { reviewId: number; photoId: number },
    { rejectWithValue }
  ) => {
    try {
      await reviewService.deleteReviewPhoto(reviewId, photoId);
      return { reviewId, photoId };
    } catch (error: any) {
      return rejectWithValue(error.response?.data || "Failed to delete photo");
    }
  }
);

const reviewSlice = createSlice({
  name: "reviews",
  initialState,
  reducers: {
    clearReviews: (state) => {
      state.reviews = [];
      state.currentPage = 1;
      state.totalPages = 0;
      state.totalItems = 0;
    },
  },
  extraReducers: (builder) => {
    builder
      .addCase(fetchProductReviews.pending, (state) => {
        state.isLoading = true;
        state.error = null;
      })
      .addCase(fetchProductReviews.fulfilled, (state, action) => {
        state.isLoading = false;
        state.reviews = action.payload.reviews;
        state.currentPage = action.payload.pagination.currentPage;
        state.totalPages = action.payload.pagination.totalPages;
        state.totalItems = action.payload.pagination.totalItems;
      })
      .addCase(fetchProductReviews.rejected, (state, action) => {
        state.isLoading = false;
        state.error = action.payload as string;
      })
      .addCase(addProductReview.pending, (state) => {
        state.addReviewLoading = true;
        state.addReviewError = null;
      })
      .addCase(addProductReview.fulfilled, (state) => {
        state.addReviewLoading = false;
      })
      .addCase(addProductReview.rejected, (state, action) => {
        state.addReviewLoading = false;
        state.addReviewError = action.payload as string;
      })
      .addCase(addReviewReaction.fulfilled, (state, action) => {
        const reviewIndex = state.reviews.findIndex(
          (r) => r.id === action.payload.reviewId
        );
        if (reviewIndex !== -1) {
          state.reviews[reviewIndex] = updateReviewReactionState(
            state.reviews[reviewIndex],
            action.payload.isPositive
          ) as Review;
        }

        if (state.userReview?.id === action.payload.reviewId) {
          state.userReview = updateReviewReactionState(
            state.userReview,
            action.payload.isPositive
          );
        }
      })
      .addCase(fetchUserReview.fulfilled, (state, action) => {
        state.userReview = action.payload;
      })
      .addCase(updateProductReview.pending, (state) => {
        state.updateReviewLoading = true;
        state.updateReviewError = null;
      })
      .addCase(updateProductReview.fulfilled, (state, action) => {
        state.updateReviewLoading = false;
        if (state.userReview) {
          state.userReview = {
            ...state.userReview,
            ...action.payload,
          };
        }
        const reviewIndex = state.reviews.findIndex(
          (r) => r.id === action.payload.reviewId
        );
        if (reviewIndex !== -1) {
          state.reviews[reviewIndex] = {
            ...state.reviews[reviewIndex],
            ...action.payload,
          };
        }
      })
      .addCase(updateProductReview.rejected, (state, action) => {
        state.updateReviewLoading = false;
        state.updateReviewError = action.payload as string;
      })
      .addCase(deleteReviewPhoto.fulfilled, (state, action) => {
        if (
          state.userReview &&
          state.userReview.id === action.payload.reviewId
        ) {
          state.userReview = {
            ...state.userReview,
            photos: state.userReview.photos.filter(
              (photo) => photo.id !== action.payload.photoId
            ),
          };
        }

        const reviewIndex = state.reviews.findIndex(
          (r) => r.id === action.payload.reviewId
        );
        if (reviewIndex !== -1) {
          state.reviews[reviewIndex] = {
            ...state.reviews[reviewIndex],
            photos: state.reviews[reviewIndex].photos.filter(
              (photo) => photo.id !== action.payload.photoId
            ),
          };
        }
      });
  },
});

export const { clearReviews } = reviewSlice.actions;
export default reviewSlice.reducer;
