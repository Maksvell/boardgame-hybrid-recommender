import {
  Box,
  Typography,
  FormControl,
  Select,
  MenuItem,
  Button,
  CircularProgress,
} from "@mui/material";
import { paymentSection } from "./cartStyles";

interface PaymentSectionProps {
  paymentType: number;
  deliveryType: number;
  totalAmount: number;
  isSubmitting: boolean;
  onPaymentTypeChange: (value: number) => void;
  onDeliveryTypeChange: (value: number) => void;
  onCreateOrder: () => void;
}

export const PaymentSection = ({
  paymentType,
  deliveryType,
  totalAmount,
  isSubmitting,
  onPaymentTypeChange,
  onDeliveryTypeChange,
  onCreateOrder,
}: PaymentSectionProps) => {
  return (
    <>
      <Box sx={paymentSection.container}>
        <FormControl fullWidth sx={paymentSection.formControl}>
          <Typography>Payment Type</Typography>
          <Select
            value={paymentType}
            onChange={(e) => onPaymentTypeChange(e.target.value as number)}
          >
            <MenuItem value={1}>Credit Card</MenuItem>
            <MenuItem value={2}>PayPal</MenuItem>
            <MenuItem value={3}>Bank Transfer</MenuItem>
            <MenuItem value={4}>Cash on Delivery</MenuItem>
          </Select>
        </FormControl>

        <FormControl fullWidth sx={paymentSection.formControl}>
          <Typography>Delivery Type</Typography>
          <Select
            value={deliveryType}
            onChange={(e) => onDeliveryTypeChange(e.target.value as number)}
          >
            <MenuItem value={1}>Standard</MenuItem>
            <MenuItem value={2}>Express</MenuItem>
            <MenuItem value={3}>Overnight</MenuItem>
            <MenuItem value={4}>Pickup</MenuItem>
          </Select>
        </FormControl>
      </Box>

      <Box sx={paymentSection.totalBox}>
        <Typography variant="h6">Total:</Typography>
        <Typography variant="h6" color="primary">
          ${totalAmount.toFixed(2)}
        </Typography>
      </Box>

      <Box sx={paymentSection.actionsBox}>
        <Button
          variant="contained"
          color="primary"
          onClick={onCreateOrder}
          disabled={isSubmitting}
        >
          {isSubmitting ? <CircularProgress size={24} /> : "Create Order"}
        </Button>
      </Box>
    </>
  );
};
