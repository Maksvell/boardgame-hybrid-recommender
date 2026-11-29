import {
  Accordion,
  AccordionSummary,
  AccordionDetails,
  Box,
  Typography,
  Chip,
} from "@mui/material";
import { ExpandMore } from "@mui/icons-material";
import { GetOrder } from "../../../models/Order/GetOrder";
import { OrderDetails } from "./OrderDetails";
import { OrderActionButtons } from "./OrderActionButtons";
import { OrderItemsTable } from "./OrderItemsTable";
import { orderAccordion } from "./userOrdersStyles";

interface OrderAccordionProps {
  order: GetOrder;
  formatDate: (date: string) => string;
  getStatusColor: (status: string) => string;
  onCheckout: (order: GetOrder) => void;
  onGetReceipt: (id: number) => void;
  onOrderDeleted: () => void;
}

export const OrderAccordion = ({
  order,
  formatDate,
  getStatusColor,
  onCheckout,
  onGetReceipt,
  onOrderDeleted,
}: OrderAccordionProps) => (
  <Accordion key={order.id} sx={orderAccordion.accordion}>
    <AccordionSummary expandIcon={<ExpandMore />}>
      <Box sx={orderAccordion.summaryContainer}>
        <Box sx={orderAccordion.titleSection}>
          <Typography variant="h6">Order #{order.id}</Typography>
          <Chip
            label={order.status}
            color={
              getStatusColor(order.status) as
                | "default"
                | "primary"
                | "secondary"
                | "error"
                | "info"
                | "success"
                | "warning"
            }
            size="small"
          />
        </Box>
        <Typography variant="subtitle1" sx={orderAccordion.date}>
          {formatDate(order.creationDate)}
        </Typography>
      </Box>
    </AccordionSummary>

    <AccordionDetails>
      <Box sx={orderAccordion.detailsContainer}>
        <OrderDetails
          paymentType={order.paymentType}
          deliveryType={order.deliveryType}
          estimatedDeliveryDate={order.estimatedDeliveryDate}
          price={order.price}
          formatDate={formatDate}
        />
        <OrderActionButtons
          order={order}
          onCheckout={onCheckout}
          onGetReceipt={onGetReceipt}
          onOrderDeleted={onOrderDeleted}
        />
        <OrderItemsTable items={order.elementsOfOrder} />
      </Box>
    </AccordionDetails>
  </Accordion>
);
