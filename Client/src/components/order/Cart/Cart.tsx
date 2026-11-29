import { useState } from "react";
import { Container, Typography, Paper } from "@mui/material";
import { useDispatch, useSelector } from "react-redux";
import { useNavigate } from "react-router-dom";
import { RootState, AppDispatch } from "../../../store/store";
import {
  removeFromCart,
  updateQuantity,
  clearCart,
} from "../../../store/cartSlice";
import { orderService } from "../../../services/orderService";
import { CartItem } from "./CartItem";
import { CartEmpty } from "./CartEmpty";
import { PaymentSection } from "./PaymentSection";
import { cart } from "./cartStyles";

export const Cart = () => {
  const dispatch = useDispatch<AppDispatch>();
  const navigate = useNavigate();
  const { items, totalAmount } = useSelector((state: RootState) => state.cart);
  const [isSubmitting, setIsSubmitting] = useState<boolean>(false);
  const [paymentType, setPaymentType] = useState<number>(1);
  const [deliveryType, setDeliveryType] = useState<number>(1);

  const handleQuantityChange = (productId: number, newQuantity: number) => {
    if (newQuantity > 0) {
      dispatch(updateQuantity({ productId, quantity: newQuantity }));
    }
  };

  const handleRemoveItem = (productId: number) => {
    dispatch(removeFromCart(productId));
  };

  const handleCreateOrder = async () => {
    try {
      setIsSubmitting(true);
      await orderService.createOrder({
        paymentType,
        deliveryType,
        elementsOfOrder: items.map((item) => ({
          productId: item.productId,
          count: item.count,
        })),
      });

      dispatch(clearCart());
      navigate("/orders");
    } catch (error) {
      console.error("Failed to create order:", error);
    } finally {
      setIsSubmitting(false);
    }
  };

  if (items.length === 0) {
    return (
      <Container maxWidth="md" sx={cart.container}>
        <CartEmpty />
      </Container>
    );
  }

  return (
    <Container maxWidth="md" sx={cart.container}>
      <Typography variant="h4" gutterBottom>
        Shopping Cart
      </Typography>

      <Paper sx={cart.paper}>
        {items.map((item) => (
          <CartItem
            key={item.productId}
            {...item}
            onQuantityChange={handleQuantityChange}
            onRemove={handleRemoveItem}
          />
        ))}

        <PaymentSection
          paymentType={paymentType}
          deliveryType={deliveryType}
          totalAmount={totalAmount}
          isSubmitting={isSubmitting}
          onPaymentTypeChange={setPaymentType}
          onDeliveryTypeChange={setDeliveryType}
          onCreateOrder={handleCreateOrder}
        />
      </Paper>
    </Container>
  );
};
