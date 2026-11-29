import React, { useState, useEffect } from "react";
import { Box, Typography, Card, CircularProgress } from "@mui/material";
import { useSelector, useDispatch } from "react-redux";
import { RootState, AppDispatch } from "../../../../store/store";
import { AddReviewForm } from "./AddReviewForm";
import { ReviewList } from "./ReviewList";
import { SetReview } from "../../../../models/Review/SetReview";
import {
  fetchProductReviews,
  clearReviews,
  addProductReview,
  deleteProductReview,
  fetchUserReview,
  updateProductReview,
} from "../../../../store/reviewSlice";
import { useNavigate } from "react-router-dom";
import { QuickRatingSection } from "./QuickRatingSection";
import { UserReviewPreview } from "./UserReviewPreview";
import { UserReviewCard } from "./UserReviewCard";
import { ErrorDisplay } from "../../../common/ErrorDisplay";
import { reviewsSection } from "./reviewStyles";

interface ReviewsSectionProps {
  productId: number;
  onPhotoClick?: (url: string, index: number) => void;
  onReviewChange?: () => void;
}

export const ReviewsSection: React.FC<ReviewsSectionProps> = ({
  productId,
  onPhotoClick,
  onReviewChange,
}) => {
  const navigate = useNavigate();
  const dispatch = useDispatch<AppDispatch>();
  const { user } = useSelector((state: RootState) => state.auth);
  const {
    reviews,
    totalPages,
    isLoading,
    error,
    addReviewError,
    userReview,
    updateReviewError,
  } = useSelector((state: RootState) => state.reviews);

  const [showReviewForm, setShowReviewForm] = useState(false);
  const [currentPage, setCurrentPage] = useState(1);
  const [pageSize, setPageSize] = useState(10);
  const [orderBy, setOrderBy] = useState("date");

  useEffect(() => {
    if (productId && user) {
      dispatch(fetchUserReview(productId));
    }
  }, [dispatch, productId, user]);

  useEffect(() => {
    if (productId) {
      dispatch(
        fetchProductReviews({
          productId,
          params: {
            pageNumber: currentPage,
            pageSize,
            withText: true,
            orderBy,
          },
        })
      );
    }

    return () => {
      dispatch(clearReviews());
    };
  }, [dispatch, productId, currentPage, pageSize, orderBy]);

  const handlePageSizeChange = (newPageSize: number) => {
    setPageSize(newPageSize);
    setCurrentPage(1);
  };

  const handleOrderByChange = (newOrderBy: string) => {
    setOrderBy(newOrderBy);
    setCurrentPage(1);
  };

  const handleQuickRating = async (rating: number) => {
    if (!user) {
      navigate("/register");
      return;
    }

    try {
      if (userReview && userReview.rating === rating) {
        return;
      }
      if (userReview) {
        await dispatch(
          updateProductReview({
            reviewId: userReview.id,
            review: { productId, rating },
          })
        ).unwrap();
      } else {
        await dispatch(
          addProductReview({
            productId,
            rating,
          })
        ).unwrap();
      }
      dispatch(fetchUserReview(productId));
      onReviewChange?.();
    } catch (error) {
      console.error("Error setting rating:", error);
    }
  };

  const handleReviewSubmit = async (review: SetReview) => {
    try {
      if (userReview) {
        await dispatch(
          updateProductReview({
            reviewId: userReview.id,
            review,
          })
        ).unwrap();
      } else {
        await dispatch(addProductReview(review)).unwrap();
      }
      setShowReviewForm(false);
      dispatch(fetchUserReview(productId));
      dispatch(
        fetchProductReviews({
          productId,
          params: {
            pageNumber: 1,
            pageSize: 10,
            withText: true,
            orderBy: "date",
          },
        })
      );
      onReviewChange?.();
    } catch (error) {
      console.error("Error submitting review:", error);
    }
  };

  const handleDeleteReview = async (reviewId: number) => {
    try {
      await dispatch(deleteProductReview(reviewId)).unwrap();
      dispatch(fetchUserReview(productId));
      dispatch(
        fetchProductReviews({
          productId,
          params: {
            pageNumber: 1,
            pageSize: 10,
            withText: true,
            orderBy: "date",
          },
        })
      );
    } catch (error) {
      console.error("Error deleting review:", error);
    }
  };

  const renderUserReviewSection = () => {
    if (!user) return null;

    if (!userReview) {
      return (
        <QuickRatingSection
          onRatingChange={handleQuickRating}
          onWriteReviewClick={() => setShowReviewForm(true)}
        />
      );
    }

    if (!userReview.text) {
      return (
        <UserReviewPreview
          rating={userReview.rating}
          onRatingChange={handleQuickRating}
          onUpdateClick={() => setShowReviewForm(true)}
        />
      );
    }

    return (
      <UserReviewCard
        review={userReview}
        onPhotoClick={onPhotoClick}
        onUpdateClick={() => setShowReviewForm(true)}
        onDeleteClick={() => handleDeleteReview(userReview.id)}
      />
    );
  };

  return (
    <Card variant="outlined" sx={reviewsSection.container}>
      <Typography variant="h5" sx={reviewsSection.title}>
        Reviews
      </Typography>

      {(!reviews || reviews.length === 0) && (
        <Typography variant="h6" sx={reviewsSection.noReviewsText}>
          No reviews found
        </Typography>
      )}

      {renderUserReviewSection()}

      {addReviewError && <ErrorDisplay error={addReviewError} />}
      {updateReviewError && <ErrorDisplay error={updateReviewError} />}

      {showReviewForm && (
        <AddReviewForm
          productId={productId}
          initialValues={userReview || undefined}
          onSubmit={handleReviewSubmit}
          onCancel={() => setShowReviewForm(false)}
        />
      )}

      {isLoading ? (
        <Box sx={reviewsSection.loadingContainer}>
          <CircularProgress />
        </Box>
      ) : error ? (
        <Typography color="error">{error}</Typography>
      ) : (
        <ReviewList
          reviews={reviews.filter(
            (review) => review.text && review.id !== userReview?.id
          )}
          totalPages={totalPages}
          pageSize={pageSize}
          currentPage={currentPage}
          currentUserId={user?.id}
          orderBy={orderBy}
          onPageSizeChange={handlePageSizeChange}
          onOrderByChange={handleOrderByChange}
          onPageChange={setCurrentPage}
          onPhotoClick={onPhotoClick}
          onDeleteReview={handleDeleteReview}
        />
      )}
    </Card>
  );
};
