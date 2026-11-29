import React, { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import {
  Alert,
  Box,
  CircularProgress,
  Container,
  Pagination,
  Paper,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Typography,
} from "@mui/material";
import { historyService, StockHistoryItem } from "../../services/historyService";

const PAGE_SIZE = 20;

// журнал змін каталогу й залишків на складі (FR-36), доступний адміністратору
export const StockHistoryPage: React.FC = () => {
  const [items, setItems] = useState<StockHistoryItem[]>([]);
  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(0);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const load = async () => {
      setLoading(true);
      try {
        const result = await historyService.getHistory(page, PAGE_SIZE);
        setItems(result.items);
        setTotalPages(result.pagination.totalPages);
        setError(null);
      } catch {
        setError("Failed to load the stock log.");
      } finally {
        setLoading(false);
      }
    };
    load();
  }, [page]);

  return (
    <Container maxWidth="lg" sx={{ py: 4 }}>
      <Typography variant="h4" component="h1" gutterBottom>
        Stock Log
      </Typography>

      {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}

      {loading ? (
        <Box sx={{ display: "flex", justifyContent: "center", py: 4 }}>
          <CircularProgress />
        </Box>
      ) : items.length === 0 ? (
        <Typography color="text.secondary">The log is empty.</Typography>
      ) : (
        <TableContainer component={Paper}>
          <Table size="small">
            <TableHead>
              <TableRow>
                <TableCell>Date</TableCell>
                <TableCell>Product</TableCell>
                <TableCell>User</TableCell>
                <TableCell>Change</TableCell>
                <TableCell>Details</TableCell>
              </TableRow>
            </TableHead>
            <TableBody>
              {items.map((item) => (
                <TableRow key={item.id}>
                  <TableCell sx={{ whiteSpace: "nowrap" }}>
                    {new Date(item.date).toLocaleString()}
                  </TableCell>
                  <TableCell>
                    <Link to={`/product/${item.productId}`}>#{item.productId}</Link>
                  </TableCell>
                  <TableCell>
                    <Link to={`/user/${item.userId}`}>#{item.userId}</Link>
                  </TableCell>
                  <TableCell>{item.title}</TableCell>
                  <TableCell sx={{ maxWidth: 420, wordBreak: "break-word" }}>
                    {item.description}
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        </TableContainer>
      )}

      {totalPages > 1 && (
        <Box sx={{ display: "flex", justifyContent: "center", mt: 2 }}>
          <Pagination count={totalPages} page={page} onChange={(_, p) => setPage(p)} color="primary" />
        </Box>
      )}
    </Container>
  );
};
