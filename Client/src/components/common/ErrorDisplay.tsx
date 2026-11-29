import React from "react";
import { Typography } from "@mui/material";
import { ValidationError } from "../../models/Errors/ValidationError";

interface ErrorDisplayProps {
  error: unknown;
}

export const ErrorDisplay: React.FC<ErrorDisplayProps> = ({ error }) => {
  const getErrorMessage = (error: unknown): string => {
    if (typeof error === "object" && error !== null) {
      const validationError = error as ValidationError;

      if (validationError.errors) {
        const errorMessages = Object.values(validationError.errors)
          .flat()
          .join("\n");

        return errorMessages || validationError.title;
      }
    }

    if (error instanceof Error) return error.message;
    if (typeof error === "string") return error;

    return "An unexpected error occurred";
  };

  return (
    <Typography color="error" variant="body2" sx={{ mb: 2 }}>
      {getErrorMessage(error)}
    </Typography>
  );
};
