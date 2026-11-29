import React from "react";
import {
  Box,
  Card,
  CardContent,
  Typography,
  Rating,
  ImageList,
  ImageListItem,
  Pagination,
  Avatar,
  IconButton,
  FormControl,
  InputLabel,
  MenuItem,
  Select,
} from "@mui/material";
import { Review } from "../../../../models/Review/Review";
import { Delete } from "@mui/icons-material";
import ReviewReactions from "./ReviewReaction";
import { useNavigate } from "react-router-dom";
import { formatDate } from "../../../../utils/formatDate";
import { reviewList } from "./reviewStyles";
import { isModerator } from "../../../../utils/isModerator";
import { useSelector } from "react-redux";
import { RootState } from "../../../../store/store";

interface ReviewListProps {
  reviews: Review[];
  totalPages: number;
  currentPage: number;
  pageSize: number;
  orderBy: string;
  currentUserId?: number;
  onOrderByChange: (orderBy: string) => void;
  onPageChange: (page: number) => void;
  onPageSizeChange: (pageSize: number) => void;
  onPhotoClick?: (url: string, index: number) => void;
  onDeleteReview?: (reviewId: number) => void;
}

export const ReviewList: React.FC<ReviewListProps> = ({
  reviews,
  totalPages,
  currentPage,
  pageSize,
  orderBy,
  currentUserId,
  onOrderByChange,
  onPageChange,
  onPageSizeChange,
  onPhotoClick,
  onDeleteReview,
}) => {
  const navigate = useNavigate();
  const { user } = useSelector((state: RootState) => state.auth);
  return (
    <Box>
      <Box sx={reviewList.controlsContainer}>
        <FormControl sx={reviewList.select}>
          <InputLabel>Order By</InputLabel>
          <Select
            value={orderBy}
            label="Order By"
            onChange={(e) => onOrderByChange(e.target.value)}
          >
            <MenuItem value="date">Latest</MenuItem>
            <MenuItem value="oldest">Oldest</MenuItem>
            <MenuItem value="popular">Popular</MenuItem>
            <MenuItem value="positive">Positive</MenuItem>
            <MenuItem value="negative">Negative</MenuItem>
          </Select>
        </FormControl>

        <FormControl sx={reviewList.select}>
          <InputLabel>Page Size</InputLabel>
          <Select
            value={pageSize}
            label="Page Size"
            onChange={(e) => onPageSizeChange(Number(e.target.value))}
          >
            <MenuItem value={5}>5</MenuItem>
            <MenuItem value={10}>10</MenuItem>
            <MenuItem value={20}>20</MenuItem>
            <MenuItem value={50}>50</MenuItem>
          </Select>
        </FormControl>
      </Box>

      {reviews.map((review) => (
        <Card key={review.id} sx={reviewList.reviewCard}>
          <CardContent>
            <Box sx={reviewList.reviewHeader}>
              <Avatar
                src={review.userPhoto?.url}
                sx={reviewList.userAvatar}
                onClick={() => {
                  navigate(`/user/${review.userId}`);
                }}
              >
                {review?.username?.[0].toUpperCase()}
              </Avatar>
              <Box sx={reviewList.userInfoContainer}>
                <Typography
                  variant="subtitle2"
                  onClick={() => {
                    navigate(`/user/${review.userId}`);
                  }}
                >
                  {review.username}
                </Typography>
                <Typography variant="caption" color="text.secondary">
                  {formatDate(review.date)}
                </Typography>
              </Box>
            </Box>
            <Typography variant="body1" sx={{ mt: 1 }}>
              {review.text}
            </Typography>
            <Rating value={review.rating} readOnly size="small" />
            {review.photos.length > 0 && (
              <ImageList sx={reviewList.reviewPhotos}>
                {review.photos.map((photo, index) => (
                  <ImageListItem
                    key={photo.id}
                    onClick={() => onPhotoClick?.(photo.url, index)}
                    sx={{ cursor: "pointer" }}
                  >
                    <img src={photo.url} alt={`Review photo ${index + 1}`} />
                  </ImageListItem>
                ))}
              </ImageList>
            )}
            <Box sx={reviewList.reactioBox}>
              <ReviewReactions
                reviewId={review.id}
                positiveReactions={review.numOfPositiveReactions}
                negativeReactions={review.numOfNegativeReactions}
                currentUserReaction={review.currentUserReaction}
              />

              {(review.userId === currentUserId || isModerator(user)) &&
                onDeleteReview && (
                  <IconButton
                    onClick={() => onDeleteReview(review.id)}
                    size="small"
                    color="error"
                  >
                    <Delete />
                  </IconButton>
                )}
            </Box>
          </CardContent>
        </Card>
      ))}

      {totalPages > 1 && (
        <Box sx={reviewList.paginationContainer}>
          <Pagination
            count={totalPages}
            page={currentPage}
            onChange={(_, page) => onPageChange(page)}
          />
        </Box>
      )}
    </Box>
  );
};
