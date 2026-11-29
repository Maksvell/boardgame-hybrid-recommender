import React, { useCallback, useEffect, useState } from "react";
import { useSelector } from "react-redux";
import {
  Alert,
  Box,
  Button,
  CircularProgress,
  Container,
  Dialog,
  DialogActions,
  DialogContent,
  DialogContentText,
  DialogTitle,
  Pagination,
  Paper,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  TextField,
  Typography,
} from "@mui/material";
import { productService } from "../../../services/productService";
import { Product } from "../../../models/Product/Product";
import { RootState } from "../../../store/store";
import { isAdmin } from "../../../utils/isModerator";

const PAGE_SIZE = 10;

// товари, вилучені з продажу: модератор повертає їх у каталог, адміністратор може видалити остаточно
export const WithdrawnProductsPage: React.FC = () => {
  const { user } = useSelector((state: RootState) => state.auth);
  const [products, setProducts] = useState<Product[]>([]);
  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(0);
  const [search, setSearch] = useState("");
  const [loading, setLoading] = useState(true);
  const [message, setMessage] = useState<{ type: "success" | "error"; text: string } | null>(null);
  const [toDelete, setToDelete] = useState<Product | null>(null);

  const load = useCallback(async () => {
    setLoading(true);
    try {
      const result = await productService.getWithdrawnProducts({
        pageNumber: page,
        pageSize: PAGE_SIZE,
        search,
      });
      setProducts(result.items);
      setTotalPages(result.totalPages);
    } catch {
      setMessage({ type: "error", text: "Failed to load withdrawn products." });
    } finally {
      setLoading(false);
    }
  }, [page, search]);

  useEffect(() => {
    load();
  }, [load]);

  const handleRestore = async (product: Product) => {
    try {
      await productService.restoreProduct(product.id);
      setMessage({ type: "success", text: `"${product.name}" is back in the catalog.` });
      await load();
    } catch {
      setMessage({ type: "error", text: `Failed to restore "${product.name}".` });
    }
  };

  const handleDelete = async () => {
    if (!toDelete) return;
    const product = toDelete;
    setToDelete(null);
    try {
      await productService.deleteProductPermanently(product.id);
      setMessage({ type: "success", text: `"${product.name}" was deleted permanently.` });
      await load();
    } catch {
      setMessage({ type: "error", text: `Failed to delete "${product.name}".` });
    }
  };

  return (
    <Container maxWidth="lg" sx={{ py: 4 }}>
      <Typography variant="h4" component="h1" gutterBottom>
        Withdrawn Products
      </Typography>

      <TextField
        fullWidth
        size="small"
        placeholder="Search by name..."
        value={search}
        onChange={(e) => {
          setPage(1);
          setSearch(e.target.value);
        }}
        sx={{ mb: 2 }}
      />

      {message && (
        <Alert severity={message.type} onClose={() => setMessage(null)} sx={{ mb: 2 }}>
          {message.text}
        </Alert>
      )}

      {loading ? (
        <Box sx={{ display: "flex", justifyContent: "center", py: 4 }}>
          <CircularProgress />
        </Box>
      ) : products.length === 0 ? (
        <Typography color="text.secondary">No withdrawn products.</Typography>
      ) : (
        <TableContainer component={Paper}>
          <Table size="small">
            <TableHead>
              <TableRow>
                <TableCell>ID</TableCell>
                <TableCell>Name</TableCell>
                <TableCell align="right">Price</TableCell>
                <TableCell align="center">Actions</TableCell>
              </TableRow>
            </TableHead>
            <TableBody>
              {products.map((product) => (
                <TableRow key={product.id}>
                  <TableCell>{product.id}</TableCell>
                  <TableCell>{product.name}</TableCell>
                  <TableCell align="right">${product.price.toFixed(2)}</TableCell>
                  <TableCell align="center">
                    <Button size="small" onClick={() => handleRestore(product)}>
                      Restore
                    </Button>
                    {isAdmin(user) && (
                      <Button size="small" color="error" onClick={() => setToDelete(product)}>
                        Delete permanently
                      </Button>
                    )}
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

      <Dialog open={Boolean(toDelete)} onClose={() => setToDelete(null)}>
        <DialogTitle>Delete product permanently</DialogTitle>
        <DialogContent>
          <DialogContentText>
            "{toDelete?.name}" will be deleted with its photos, files and game details. This action
            cannot be undone.
          </DialogContentText>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setToDelete(null)}>Cancel</Button>
          <Button color="error" variant="contained" onClick={handleDelete}>
            Delete
          </Button>
        </DialogActions>
      </Dialog>
    </Container>
  );
};
