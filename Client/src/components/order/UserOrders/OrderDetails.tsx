import { Box, Typography } from "@mui/material";
import { orderDetails } from "./userOrdersStyles";

interface OrderDetailsProps {
  paymentType: string;
  deliveryType: string;
  estimatedDeliveryDate: string;
  price: number;
  formatDate: (date: string) => string;
}

export const OrderDetails = ({
  paymentType,
  deliveryType,
  estimatedDeliveryDate,
  price,
  formatDate,
}: OrderDetailsProps) => (
  <Box sx={orderDetails.container}>
    <Box>
      <Typography variant="subtitle2" sx={orderDetails.label}>
        Payment Method
      </Typography>
      <Typography>{paymentType}</Typography>
    </Box>
    <Box>
      <Typography variant="subtitle2" sx={orderDetails.label}>
        Delivery Method
      </Typography>
      <Typography>{deliveryType}</Typography>
    </Box>
    <Box>
      <Typography variant="subtitle2" sx={orderDetails.label}>
        Estimated Delivery
      </Typography>
      <Typography>{formatDate(estimatedDeliveryDate)}</Typography>
    </Box>
    <Box>
      <Typography variant="subtitle2" sx={orderDetails.label}>
        Total Price
      </Typography>
      <Typography>${price.toFixed(2)}</Typography>
    </Box>
  </Box>
);
