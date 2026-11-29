import { useState } from "react";
import {
  Accordion,
  AccordionSummary,
  AccordionDetails,
  Box,
  Typography,
  Chip,
  Button,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  FormControl,
  InputLabel,
  Select,
  MenuItem,
  SelectChangeEvent,
} from "@mui/material";
import { ExpandMore } from "@mui/icons-material";
import { GetOrder } from "../../../models/Order/GetOrder";
import { OrderStatus } from "../../../models/Enums/OrderStatusEnum";
import { OrderDetails } from "../UserOrders/OrderDetails";
import { OrderItemsTable } from "../UserOrders/OrderItemsTable";
import { moderationOrderAccordion } from "./modOrdersStyles";

interface ModerationOrderAccordionProps {
  order: GetOrder;
  formatDate: (date: string) => string;
  getStatusColor: (status: string) => string;
  onUpdateStatus: (orderId: number, status: number) => Promise<void>;
}

export const ModerationOrderAccordion = ({
  order,
  formatDate,
  getStatusColor,
  onUpdateStatus,
}: ModerationOrderAccordionProps) => {
  const [isDialogOpen, setIsDialogOpen] = useState(false);
  const [selectedStatus, setSelectedStatus] = useState<number>(
    getOrderStatusValue(order.status) || OrderStatus.OrderPlaced
  );
  const [isUpdating, setIsUpdating] = useState(false);

  const handleOpenDialog = () => setIsDialogOpen(true);
  const handleCloseDialog = () => setIsDialogOpen(false);

  const handleStatusChange = (event: SelectChangeEvent<number>) => {
    setSelectedStatus(event.target.value as number);
  };

  const handleUpdateStatus = async () => {
    try {
      setIsUpdating(true);
      await onUpdateStatus(order.id, selectedStatus);
      handleCloseDialog();
    } catch (error) {
      console.error("Failed to update order status:", error);
    } finally {
      setIsUpdating(false);
    }
  };

  function getOrderStatusValue(statusString: string): number | null {
    const normalized = statusString.replace(/\s+/g, "");
    for (const [key, value] of Object.entries(OrderStatus)) {
      if (
        typeof value === "number" &&
        key.toLowerCase() === normalized.toLowerCase()
      ) {
        return value;
      }
    }
    return null;
  }

  return (
    <Accordion key={order.id} sx={moderationOrderAccordion.accordion}>
      <AccordionSummary expandIcon={<ExpandMore />}>
        <Box sx={moderationOrderAccordion.summaryContainer}>
          <Box sx={moderationOrderAccordion.titleSection}>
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
          <Typography variant="subtitle1" sx={moderationOrderAccordion.date}>
            {formatDate(order.creationDate)}
          </Typography>
        </Box>
      </AccordionSummary>

      <AccordionDetails>
        <Box sx={moderationOrderAccordion.detailsContainer}>
          <OrderDetails
            paymentType={order.paymentType}
            deliveryType={order.deliveryType}
            estimatedDeliveryDate={order.estimatedDeliveryDate}
            price={order.price}
            formatDate={formatDate}
          />

          <Box sx={moderationOrderAccordion.actionButtons}>
            <Button
              variant="contained"
              color="primary"
              onClick={handleOpenDialog}
            >
              Update Status
            </Button>
          </Box>

          <OrderItemsTable items={order.elementsOfOrder} />
        </Box>
      </AccordionDetails>

      <Dialog open={isDialogOpen} onClose={handleCloseDialog}>
        <DialogTitle>Update Order Status</DialogTitle>
        <DialogContent>
          <Box sx={moderationOrderAccordion.dialog.content}>
            <FormControl fullWidth>
              <InputLabel id="status-select-label">Status</InputLabel>
              <Select
                labelId="status-select-label"
                id="status-select"
                value={selectedStatus}
                label="Status"
                onChange={handleStatusChange}
              >
                <MenuItem value={OrderStatus.OrderPlaced}>
                  Order Placed
                </MenuItem>
                <MenuItem value={OrderStatus.OrderConfirmed}>
                  Order Confirmed
                </MenuItem>
                <MenuItem value={OrderStatus.OrderProcessing}>
                  Order Processing
                </MenuItem>
                <MenuItem value={OrderStatus.Shipped}>Shipped</MenuItem>
                <MenuItem value={OrderStatus.InTransit}>In Transit</MenuItem>
                <MenuItem value={OrderStatus.OutForDelivery}>
                  Out For Delivery
                </MenuItem>
                <MenuItem value={OrderStatus.Delivered}>Delivered</MenuItem>
              </Select>
            </FormControl>
          </Box>
        </DialogContent>
        <DialogActions>
          <Button onClick={handleCloseDialog} disabled={isUpdating}>
            Cancel
          </Button>
          <Button
            onClick={handleUpdateStatus}
            variant="contained"
            color="primary"
            disabled={isUpdating}
          >
            {isUpdating ? "Updating..." : "Update"}
          </Button>
        </DialogActions>
      </Dialog>
    </Accordion>
  );
};
