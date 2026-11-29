import React from "react";
import { Box, Typography, Button, Paper, SxProps, Theme } from "@mui/material";
import {
  CheckCircle as CheckCircleIcon,
  Error as ErrorIcon,
  ShoppingBag as ShoppingBagIcon,
} from "@mui/icons-material";
import { Link } from "react-router-dom";
import { checkoutResult } from "./userOrdersStyles";

interface CheckoutResultProps {
  sx?: SxProps<Theme>;
}

export const SuccessCheckout: React.FC<CheckoutResultProps> = () => {
  return (
    <Paper elevation={3} sx={checkoutResult.paper}>
      <CheckCircleIcon color="success" sx={checkoutResult.icon} />

      <Typography variant="h5" component="h1" gutterBottom>
        Thanks for your payment!
      </Typography>

      <Typography color="text.secondary" sx={checkoutResult.description}>
        Your order has been successfully processed. You can receive a receipt in
        orders section.
      </Typography>

      <Button
        component={Link}
        to="/products"
        variant="contained"
        startIcon={<ShoppingBagIcon />}
        sx={checkoutResult.button}
      >
        Continue Shopping
      </Button>
    </Paper>
  );
};

export const FailedCheckout: React.FC<CheckoutResultProps> = () => {
  return (
    <Paper elevation={3} sx={checkoutResult.failedPaper}>
      <ErrorIcon color="error" sx={checkoutResult.icon} />

      <Typography variant="h5" component="h1" gutterBottom>
        Payment Failed
      </Typography>

      <Typography color="text.secondary" sx={checkoutResult.description}>
        We were unable to process your payment. Please try again or contact
        support if the problem persists.
      </Typography>

      <Box sx={checkoutResult.buttonContainer}>
        <Button
          variant="outlined"
          color="primary"
          onClick={() => window.history.back()}
        >
          Try Again
        </Button>

        <Button
          component={Link}
          to="/products"
          variant="contained"
          startIcon={<ShoppingBagIcon />}
        >
          Return to Products
        </Button>
      </Box>
    </Paper>
  );
};
