import React, { useEffect, useState } from "react";
import { Box, Typography, Button, Paper, SxProps, Theme } from "@mui/material";
import {
  CheckCircle as CheckCircleIcon,
  Error as ErrorIcon,
  ShoppingBag as ShoppingBagIcon,
} from "@mui/icons-material";
import { Link, useSearchParams } from "react-router-dom";
import { orderService } from "../../../services/orderService";
import { checkoutResult } from "./userOrdersStyles";

interface CheckoutResultProps {
  sx?: SxProps<Theme>;
}

export const SuccessCheckout: React.FC<CheckoutResultProps> = () => {
  const [searchParams] = useSearchParams();
  const sessionId = searchParams.get("session_id");
  const [state, setState] = useState<"checking" | "confirmed" | "failed">(
    sessionId ? "checking" : "failed"
  );
  const [orderId, setOrderId] = useState<number | null>(null);

  // Stripe повертає ідентифікатор сесії; сервер перевіряє оплату і позначає замовлення підтвердженим
  useEffect(() => {
    if (!sessionId) return;
    orderService
      .confirmPayment(sessionId)
      .then((id) => {
        setOrderId(id);
        setState("confirmed");
      })
      .catch(() => setState("failed"));
  }, [sessionId]);

  if (state === "checking") {
    return (
      <Paper elevation={3} sx={checkoutResult.paper}>
        <Typography variant="h6">Checking your payment...</Typography>
      </Paper>
    );
  }

  if (state === "failed") {
    return <FailedCheckout />;
  }

  return (
    <Paper elevation={3} sx={checkoutResult.paper}>
      <CheckCircleIcon color="success" sx={checkoutResult.icon} />

      <Typography variant="h5" component="h1" gutterBottom>
        Thanks for your payment!
      </Typography>

      <Typography color="text.secondary" sx={checkoutResult.description}>
        Order #{orderId} has been paid and confirmed. You can receive a receipt
        in the orders section.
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
