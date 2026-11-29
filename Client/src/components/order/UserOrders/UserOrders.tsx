import React, { useEffect, useState } from "react";
import {
  Container,
  Typography,
  Box,
  TablePagination,
  CircularProgress,
  Alert,
} from "@mui/material";
import { GetOrder } from "../../../models/Order/GetOrder";
import { orderService } from "../../../services/orderService";
import { EmptyOrdersState } from "./EmptyOrders";
import { OrderAccordion } from "./OrderAccordion";
import { PaginationHeaders } from "../../../models/Common/PaginationHeader";
import { getStatusColor } from "../../../utils/getStatusColor";
import { formatDate } from "../../../utils/formatDate";
import { userOrders } from "./userOrdersStyles";

export const UserOrders = () => {
  const [orders, setOrders] = useState<GetOrder[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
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
      const response = await orderService.getOrders(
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
      setError("Failed to fetch orders. Please try again later.");
      console.error("Error fetching orders:", err);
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

  const handleCheckout = async (order: GetOrder) => {
    try {
      const url = await orderService.checkout(order);
      console.log("Redirecting to:", url);

      if (typeof url === "string" && url.startsWith("http")) {
        window.location.href = url;
      } else {
        console.error("Invalid URL received:", url);
      }
    } catch (error) {
      console.error("Failed to create checkout session:", error);
      alert("Failed to initiate checkout. Please try again.");
    }
  };

  const handleGetReceipt = async (id: number) => {
    try {
      const receiptData = await orderService.getReceipt(id);
      const blob = new Blob([receiptData], { type: "application/pdf" });
      const url = window.URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.style.display = "none";
      a.href = url;
      a.download = `OrderReceipt_${id}.pdf`;
      document.body.appendChild(a);
      a.click();
      document.body.removeChild(a);
      window.URL.revokeObjectURL(url);
    } catch (error) {
      console.error("Failed to fetch receipt:", error);
    }
  };

  if (loading) {
    return (
      <Box sx={userOrders.loadingContainer}>
        <CircularProgress />
      </Box>
    );
  }

  if (error) {
    return (
      <Container sx={userOrders.errorContainer}>
        <Alert severity="error">{error}</Alert>
      </Container>
    );
  }

  return (
    <Container sx={userOrders.container}>
      <Typography variant="h4" sx={userOrders.title}>
        My Orders
      </Typography>

      {orders.length === 0 ? (
        <EmptyOrdersState />
      ) : (
        <Box>
          {orders.map((order) => (
            <OrderAccordion
              key={order.id}
              order={order}
              formatDate={formatDate}
              getStatusColor={getStatusColor}
              onCheckout={handleCheckout}
              onGetReceipt={handleGetReceipt}
              onOrderDeleted={fetchOrders}
            />
          ))}

          <TablePagination
            component="div"
            count={paginationInfo.totalItems}
            rowsPerPage={paginationInfo.itemsPerPage}
            page={paginationInfo.currentPage - 1}
            onPageChange={handleChangePage}
            onRowsPerPageChange={handleChangeRowsPerPage}
            rowsPerPageOptions={[5, 10, 25]}
          />
        </Box>
      )}
    </Container>
  );
};
