import { Typography, Paper, Button } from "@mui/material";
import { useNavigate } from "react-router-dom";
import { cartEmpty } from "./cartStyles";

export const CartEmpty = () => {
  const navigate = useNavigate();

  return (
    <Paper sx={{ p: 4, textAlign: "center" }}>
      <Typography variant="h5" gutterBottom>
        Your cart is empty
      </Typography>
      <Button
        variant="contained"
        color="primary"
        onClick={() => navigate("/products")}
        sx={cartEmpty.button}
      >
        Continue Shopping
      </Button>
    </Paper>
  );
};
