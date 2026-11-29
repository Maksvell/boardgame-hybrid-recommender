import { configureStore } from '@reduxjs/toolkit';
import { 
  persistStore, 
  persistReducer,
  FLUSH,
  REHYDRATE,
  PAUSE,
  PERSIST,
  PURGE,
  REGISTER 
} from 'redux-persist';
import storage from 'redux-persist/lib/storage';
import authReducer from './authSlice';
import reviewReducer from './reviewSlice';
import cartReducer from './cartSlice'

const persistConfig = {
  key: 'root',
  version: 1,
  storage,
  // persistReducer обгортає саме authReducer, тому перелічуємо поля цього зрізу
  whitelist: ['user', 'isAuthenticated']
};

const persistedReducer = persistReducer(persistConfig, authReducer);

// кошик теж зберігаємо в localStorage, щоб він не зникав після перезавантаження сторінки
const cartPersistConfig = { key: 'cart', version: 1, storage };
const persistedCartReducer = persistReducer(cartPersistConfig, cartReducer);

export const store = configureStore({
  reducer: {
    auth: persistedReducer,
    reviews: reviewReducer,
    cart: persistedCartReducer,
  },
  middleware: (getDefaultMiddleware) =>
    getDefaultMiddleware({
      serializableCheck: {
        ignoredActions: [FLUSH, REHYDRATE, PAUSE, PERSIST, PURGE, REGISTER],
      },
    }),
});

export const persistor = persistStore(store);

export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;