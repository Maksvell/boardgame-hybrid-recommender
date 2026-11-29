import {
  TableContainer,
  Paper,
  Table,
  TableHead,
  TableRow,
  TableCell,
  TableBody,
} from "@mui/material";
import { orderItemsTable } from "./userOrdersStyles";

interface OrderItem {
  productName: string;
  count: number;
  productPrice: number;
}

interface OrderItemsTableProps {
  items: OrderItem[];
}

export const OrderItemsTable = ({ items }: OrderItemsTableProps) => (
  <TableContainer component={Paper} sx={orderItemsTable.container}>
    <Table size="small">
      <TableHead>
        <TableRow>
          <TableCell>Product</TableCell>
          <TableCell align="right">Quantity</TableCell>
          <TableCell align="right">Price</TableCell>
          <TableCell align="right">Total</TableCell>
        </TableRow>
      </TableHead>
      <TableBody>
        {items.map((item, index) => (
          <TableRow key={index}>
            <TableCell>{item.productName}</TableCell>
            <TableCell align="right">{item.count}</TableCell>
            <TableCell align="right">${item.productPrice.toFixed(2)}</TableCell>
            <TableCell align="right">
              ${(item.count * item.productPrice).toFixed(2)}
            </TableCell>
          </TableRow>
        ))}
      </TableBody>
    </Table>
  </TableContainer>
);
