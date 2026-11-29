import { Typography, Box, IconButton, TextField, Divider } from "@mui/material";
import { Delete, Add, Remove } from "@mui/icons-material";
import { Link } from "react-router-dom";
import { cartItem } from "./cartStyles";

interface CartItemProps {
  productId: number;
  productName: string;
  price: number;
  count: number;
  onQuantityChange: (productId: number, newQuantity: number) => void;
  onRemove: (productId: number) => void;
}

export const CartItem = ({
  productId,
  productName,
  price,
  count,
  onQuantityChange,
  onRemove,
}: CartItemProps) => {
  return (
    <Box sx={cartItem.container}>
      <Box sx={cartItem.itemBox}>
        <Box
          component={Link}
          to={`/product/${productId}`}
          sx={cartItem.productLink}
        >
          <Typography>{productName}</Typography>
        </Box>

        <Box sx={cartItem.priceBox}>
          <Typography color="primary">${price}</Typography>
        </Box>

        <Box sx={cartItem.quantityBox}>
          <IconButton
            size="small"
            onClick={() => onQuantityChange(productId, count - 1)}
          >
            <Remove />
          </IconButton>
          <TextField
            size="small"
            value={count}
            onChange={(e) => {
              const value = parseInt(e.target.value);
              if (!isNaN(value)) {
                onQuantityChange(productId, value);
              }
            }}
            sx={cartItem.quantityField}
          />
          <IconButton
            size="small"
            onClick={() => onQuantityChange(productId, count + 1)}
          >
            <Add />
          </IconButton>
        </Box>

        <Box sx={cartItem.actionsBox}>
          <IconButton color="error" onClick={() => onRemove(productId)}>
            <Delete />
          </IconButton>
        </Box>
      </Box>
      <Divider sx={cartItem.divider} />
    </Box>
  );
};
