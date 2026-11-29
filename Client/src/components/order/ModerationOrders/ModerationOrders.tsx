import React, { useEffect, useState } from "react";
import {
  Container,
  Typography,
  Box,
  TablePagination,
  CircularProgress,
  Alert,
  Snackbar,
} from "@mui/material";
import { GetOrder } from "../../../models/Order/GetOrder";
import { orderService } from "../../../services/orderService";
import { ModerationOrderAccordion } from "./ModerationOrderAccordion";
import { PaginationHeaders } from "../../../models/Common/PaginationHeader";
import { getStatusColor } from "../../../utils/getStatusColor";
import { formatDate } from "../../../utils/formatDate";
import { EmptyOrdersState } from "../UserOrders/EmptyOrders";
import { moderationOrders } from "./modOrdersStyles";

export const ModerationOrders = () => {
  const [orders, setOrders] = useState<GetOrder[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [notification, setNotification] = useState<{
    open: boolean;
    message: string;
    severity: "success" | "error";
  }>({
    open: false,
    message: "",
    severity: "success",
  });
  const [paginationInfo, setPaginationInfo] = useState<PaginationHeaders>({
    currentPage: 1,
    itemsPerPage: 10,
    totalItems: 0,
    totalPages: 0,
  });

  useEffect(() => {
    fetchOrders();
  }, [paginationInfo.currentPage, paginationInfo.itemsPerPage]);

  const fetchOrders = async () => {
    try {
      setLoading(true);
      const response = await orderService.getOrdersModeration(
        paginationInfo.currentPage,
        paginationInfo.itemsPerPage
      );

      const currentPage =
        parseInt(JSON.parse(response.headers["pagination"]).currentPage) || 1;
      const itemsPerPage =
        parseInt(JSON.parse(response.headers["pagination"]).itemsPerPage) || 10;
      const totalItems =
        parseInt(JSON.parse(response.headers["pagination"]).totalItems) || 0;
      const totalPages =
        parseInt(JSON.parse(response.headers["pagination"]).totalPages) || 0;

      setPaginationInfo({
        currentPage,
        itemsPerPage,
        totalItems,
        totalPages,
      });

      setOrders(response.data);
      setError(null);
    } catch (err) {
      setError(
        "Failed to fetch orders for moderation. Please try again later."
      );
      console.error("Error fetching moderation orders:", err);
    } finally {
      setLoading(false);
    }
  };

  const handleChangePage = (_event: unknown, newPage: number) => {
    setPaginationInfo((prev) => ({
      ...prev,
      currentPage: newPage + 1,
    }));
  };

  const handleChangeRowsPerPage = (
    event: React.ChangeEvent<HTMLInputElement>
  ) => {
    setPaginationInfo((prev) => ({
      ...prev,
      pageSize: parseInt(event.target.value, 10),
      currentPage: 1,
    }));
  };

  const handleUpdateStatus = async (orderId: number, status: number) => {
    try {
      await orderService.updateOrderStatus(orderId, status);
      await fetchOrders();
      setNotification({
        open: true,
        message: `Order #${orderId} status updated successfully`,
        severity: "success",
      });
    } catch (error) {
      console.error("Failed to update order status:", error);
      setNotification({
        open: true,
        message: `Failed to update order #${orderId} status`,
        severity: "error",
      });
    }
  };

  const handleCloseNotification = () => {
    setNotification((prev) => ({ ...prev, open: false }));
  };

  if (loading) {
    return (
      <Box
        sx={{
          display: "flex",
          height: "16rem",
          alignItems: "center",
          justifyContent: "center",
        }}
      >
        <CircularProgress />
      </Box>
    );
  }

  if (error) {
    return (
      <Container sx={{ mt: 4 }}>
        <Alert severity="error">{error}</Alert>
      </Container>
    );
  }

  return (
    <Container sx={moderationOrders.container}>
      <Typography variant="h4" sx={moderationOrders.title}>
        Orders Moderation
      </Typography>

      {orders.length === 0 ? (
        <EmptyOrdersState />
      ) : (
        <Box>
          {orders.map((order) => (
            <ModerationOrderAccordion
              key={order.id}
              order={order}
              formatDate={formatDate}
              getStatusColor={getStatusColor}
              onUpdateStatus={handleUpdateStatus}
            />
          ))}

          <TablePagination
            component="div"
            count={paginationInfo.totalItems}
            rowsPerPage={paginationInfo.itemsPerPage}
            page={paginationInfo.currentPage - 1}
            onPageChange={handleChangePage}
            onRowsPerPageChange={handleChangeRowsPerPage}
            rowsPerPageOptions={[10, 25, 50]}
          />
        </Box>
      )}

      <Snackbar
        open={notification.open}
        autoHideDuration={6000}
        onClose={handleCloseNotification}
        message={notification.message}
      />
    </Container>
  );
};
