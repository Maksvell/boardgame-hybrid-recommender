import React, { useState } from "react";
import { Box, IconButton, Typography } from "@mui/material";
import { ThumbUp, ThumbDown } from "@mui/icons-material";
import { useDispatch, useSelector } from "react-redux";
import { addReviewReaction } from "../../../../store/reviewSlice";
import { AppDispatch, RootState } from "../../../../store/store";
import { useNavigate } from "react-router-dom";
import { reviewReactions } from "./reviewStyles";

interface ReviewReactionsProps {
  reviewId: number;
  positiveReactions: number;
  negativeReactions: number;
  currentUserReaction?: boolean | null;
}

const ReviewReactions: React.FC<ReviewReactionsProps> = ({
  reviewId,
  positiveReactions,
  negativeReactions,
  currentUserReaction,
}) => {
  const dispatch = useDispatch<AppDispatch>();
  const navigate = useNavigate();
  const [isLoading, setIsLoading] = useState(false);
  const { user } = useSelector((state: RootState) => state.auth);

  const handleReaction = async (isPositive: boolean) => {
    if (isLoading) return;

    if (!user) {
      navigate("/register");
      return;
    }

    try {
      setIsLoading(true);
      await dispatch(addReviewReaction({ reviewId, isPositive })).unwrap();
    } finally {
      setIsLoading(false);
    }
  };

  const reactionDifference = positiveReactions - negativeReactions;
  const totalReactions = positiveReactions + negativeReactions;

  return (
    <Box sx={reviewReactions.container}>
      <IconButton
        onClick={() => handleReaction(true)}
        disabled={isLoading}
        color={currentUserReaction === true ? "primary" : "default"}
        size="small"
      >
        <ThumbUp fontSize="small" />
      </IconButton>

      <Typography
        variant="body2"
        color={
          reactionDifference > 0
            ? "success.main"
            : reactionDifference < 0
            ? "error.main"
            : "text.secondary"
        }
      >
        {reactionDifference > 0 ? `+${reactionDifference}` : reactionDifference}
      </Typography>

      <IconButton
        onClick={() => handleReaction(false)}
        disabled={isLoading}
        color={currentUserReaction === false ? "primary" : "default"}
        size="small"
      >
        <ThumbDown fontSize="small" />
      </IconButton>

      <Typography variant="body2">({totalReactions})</Typography>
    </Box>
  );
};

export default ReviewReactions;
