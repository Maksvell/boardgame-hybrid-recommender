import React from "react";
import {
  Box,
  Card,
  Typography,
  Rating,
  Avatar,
  Button,
  ImageList,
  ImageListItem,
} from "@mui/material";
import ReviewReactions from "./ReviewReaction";
import { Review } from "../../../../models/Review/Review";
import { userReviewCard } from "./reviewStyles";

interface UserReviewCardProps {
  review: Review;
  onPhotoClick?: (url: string, index: number) => void;
  onUpdateClick: () => void;
  onDeleteClick: () => void;
}

export const UserReviewCard: React.FC<UserReviewCardProps> = ({
  review,
  onPhotoClick,
  onUpdateClick,
  onDeleteClick,
}) => (
  <Box sx={userReviewCard.container}>
    <Typography variant="h6">Your Review</Typography>
    <Card sx={userReviewCard.card}>
      <Box sx={userReviewCard.headerContainer}>
        <Avatar
          src={review.userPhoto?.url}
          sx={userReviewCard.avatar}
        >
          {review?.username?.[0].toUpperCase()}
        </Avatar>
        <Typography variant="subtitle2">{review.username}</Typography>
      </Box>

      <Rating value={review.rating} readOnly />
      <Typography sx={{ mt: 1 }}>{review.text}</Typography>

      {review.photos && review.photos.length > 0 && (
        <ImageList sx={userReviewCard.reviewPhotos}>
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

      <Box sx={userReviewCard.actionsContainer}>
        <ReviewReactions
          reviewId={review.id}
          positiveReactions={review.numOfPositiveReactions}
          negativeReactions={review.numOfNegativeReactions}
          currentUserReaction={review.currentUserReaction}
        />

        <Box sx={userReviewCard.actionButtons}>
          <Button variant="contained" onClick={onUpdateClick} sx={{ mr: 1 }}>
            Update Review
          </Button>
          <Button variant="outlined" color="error" onClick={onDeleteClick}>
            Delete Review
          </Button>
        </Box>
      </Box>
    </Card>
  </Box>
);
