import { Box, Button } from "@mui/material";
import { GetOrder } from "../../../models/Order/GetOrder";
import { useState } from "react";
import {
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  Typography,
} from "@mui/material";
import { orderService } from "../../../services/orderService";
import { orderActionButtons } from "./userOrdersStyles";

interface OrderActionButtonsProps {
  order: GetOrder;
  onCheckout: (order: GetOrder) => void;
  onGetReceipt: (id: number) => void;
  onOrderDeleted?: () => void;
}

export const OrderActionButtons = ({
  order,
  onCheckout,
  onGetReceipt,
  onOrderDeleted,
}: OrderActionButtonsProps) => {
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [isDeleting, setIsDeleting] = useState(false);

  const handleDeleteClick = () => {
    setDeleteDialogOpen(true);
  };

  const handleSendReceiptClick = async () => {
    try {
      await orderService.sendReceipt(order.id);
    } catch (error) {
      console.error("Failed to send receipt:", error);
    }
  };

  const handleDeleteConfirm = async () => {
    try {
      setIsDeleting(true);
      await orderService.deleteOrder(order.id);
      setDeleteDialogOpen(false);
      onOrderDeleted?.();
    } catch (error) {
      console.error("Failed to delete order:", error);
    } finally {
      setIsDeleting(false);
    }
  };

  const handleDeleteCancel = () => {
    setDeleteDialogOpen(false);
  };

  return (
    <>
      <Box sx={orderActionButtons.container}>
        {/* оплатити можна лише щойно оформлене замовлення: після оплати воно стає підтвердженим */}
        {order.status.replace(/\s+/g, "").toLowerCase() === "orderplaced" && (
          <Button
            variant="contained"
            color="primary"
            onClick={() => onCheckout(order)}
          >
            Checkout
          </Button>
        )}
        <Button
          variant="outlined"
          color="secondary"
          onClick={() => onGetReceipt(order.id)}
        >
          Get Receipt
        </Button>
        <Button
          variant="outlined"
          color="success"
          onClick={handleSendReceiptClick}
        >
          Send Receipt
        </Button>

        <Button variant="outlined" color="error" onClick={handleDeleteClick}>
          Delete Order
        </Button>
      </Box>

      <Dialog open={deleteDialogOpen} onClose={handleDeleteCancel}>
        <DialogTitle>Confirm Delete Order</DialogTitle>
        <DialogContent>
          <Typography>
            Are you sure you want to delete this order? This action cannot be
            undone.
          </Typography>
        </DialogContent>
        <DialogActions>
          <Button onClick={handleDeleteCancel} disabled={isDeleting}>
            Cancel
          </Button>
          <Button
            onClick={handleDeleteConfirm}
            color="error"
            disabled={isDeleting}
            variant="contained"
          >
            {isDeleting ? "Deleting..." : "Delete"}
          </Button>
        </DialogActions>
      </Dialog>
    </>
  );
};
