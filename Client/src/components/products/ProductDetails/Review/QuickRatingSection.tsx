import React from "react";
import { Box, Button, Typography, Rating } from "@mui/material";
import { quickRatingSection } from "./reviewStyles";

interface QuickRatingSectionProps {
  onRatingChange: (rating: number) => void;
  onWriteReviewClick: () => void;
}

export const QuickRatingSection: React.FC<QuickRatingSectionProps> = ({
  onRatingChange,
  onWriteReviewClick,
}) => (
  <Box sx={quickRatingSection.container}>
    <Typography variant="h6">Your Rating</Typography>
    <Rating
      value={null}
      onChange={(_, value) => value && onRatingChange(value)}
      precision={1}
    />
    <Box>
      <Button
        sx={quickRatingSection.writeReviewButton}
        onClick={onWriteReviewClick}
      >
        Write a Review
      </Button>
    </Box>
  </Box>
);
