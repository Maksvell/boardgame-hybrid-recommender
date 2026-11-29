import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import { Product } from '../models/Product/Product';

interface CartItem {
  productId: number;
  productName: string;
  price: number;
  count: number;
}

interface CartState {
  items: CartItem[];
  totalAmount: number;
}

const initialState: CartState = {
  items: [],
  totalAmount: 0
};

const cartSlice = createSlice({
  name: 'cart',
  initialState,
  reducers: {
    addToCart: (state, action: PayloadAction<{ product: Product; quantity: number }>) => {
      const { product, quantity } = action.payload;
      const existingItem = state.items.find(item => item.productId === product.id);

      if (existingItem) {
        existingItem.count += quantity;
      } else {
        state.items.push({
          productId: product.id,
          productName: product.name,
          price: product.price,
          count: quantity
        });
      }

      state.totalAmount = state.items.reduce((total, item) => 
        total + (item.price * item.count), 0
      );
    },
    removeFromCart: (state, action: PayloadAction<number>) => {
      state.items = state.items.filter(item => item.productId !== action.payload);
      state.totalAmount = state.items.reduce((total, item) => 
        total + (item.price * item.count), 0
      );
    },
    updateQuantity: (state, action: PayloadAction<{ productId: number; quantity: number }>) => {
      const item = state.items.find(item => item.productId === action.payload.productId);
      if (item) {
        item.count = action.payload.quantity;
        state.totalAmount = state.items.reduce((total, item) => 
          total + (item.price * item.count), 0
        );
      }
    },
    clearCart: (state) => {
      state.items = [];
      state.totalAmount = 0;
    }
  }
});

export const { addToCart, removeFromCart, updateQuantity, clearCart } = cartSlice.actions;
export default cartSlice.reducer;