import React from "react";
import { Box, Button, Typography, Rating } from "@mui/material";
import { userReviewPreview } from "./reviewStyles";

interface UserReviewPreviewProps {
  rating: number;
  onRatingChange: (rating: number) => void;
  onUpdateClick: () => void;
}

export const UserReviewPreview: React.FC<UserReviewPreviewProps> = ({
  rating,
  onRatingChange,
  onUpdateClick,
}) => (
  <Box sx={userReviewPreview.container}>
    <Typography variant="h6">Your Rating</Typography>
    <Rating
      value={rating}
      onChange={(_, value) => value && onRatingChange(value)}
      precision={1}
    />
    <Box>
      <Button sx={userReviewPreview.updateButton} onClick={onUpdateClick}>
        Update Review
      </Button>
    </Box>
  </Box>
);
