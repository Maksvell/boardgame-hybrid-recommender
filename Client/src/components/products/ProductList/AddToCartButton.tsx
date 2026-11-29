import { useState } from "react";
import { useDispatch } from "react-redux";
import { Button, IconButton, TextField, Box, Tooltip } from "@mui/material";
import { ShoppingCart as CartIcon, Add, Remove } from "@mui/icons-material";
import { addToCart } from "../../../store/cartSlice";
import { Product } from "../../../models/Product/Product";
import { addToCartButton } from "./productListStyles";

interface AddToCartButtonProps {
  product: Product;
  variant?: "compact" | "full";
  initialQuantity?: number;
}

export const AddToCartButton = ({
  product,
  variant = "compact",
  initialQuantity = 1,
}: AddToCartButtonProps) => {
  const dispatch = useDispatch();
  const [quantity, setQuantity] = useState(initialQuantity);
  const [showQuantity, setShowQuantity] = useState(variant === "full");

  const handleQuantityChange = (newValue: number) => {
    if (newValue >= 1) {
      setQuantity(newValue);
    }
  };

  const handleAddToCart = () => {
    dispatch(addToCart({ product, quantity }));
    if (variant === "compact") {
      setShowQuantity(false);
      setQuantity(1);
    }
  };

  if (variant === "compact" && !showQuantity) {
    return (
      <Button
        variant="outlined"
        startIcon={<CartIcon />}
        size="small"
        onClick={() => setShowQuantity(true)}
      >
        Add to Cart
      </Button>
    );
  }

  return (
    <Box sx={addToCartButton.container}>
      <IconButton
        size="small"
        onClick={() => handleQuantityChange(quantity - 1)}
        aria-label="Decrease quantity"
      >
        <Remove />
      </IconButton>

      <TextField
        size="small"
        value={quantity}
        onChange={(e) => {
          const value = parseInt(e.target.value);
          if (!isNaN(value)) {
            handleQuantityChange(value);
          }
        }}
        sx={addToCartButton.quantityField}
        type="number"
        inputMode="numeric"
      />

      <IconButton
        size="small"
        onClick={() => handleQuantityChange(quantity + 1)}
        aria-label="Increase quantity"
      >
        <Add />
      </IconButton>

      <Tooltip title="Add to Cart">
        <Button
          variant="contained"
          color="primary"
          onClick={handleAddToCart}
          startIcon={<CartIcon />}
        >
          {variant === "full" ? "Add to Cart" : ""}
        </Button>
      </Tooltip>
    </Box>
  );
};
