import React from "react";
import { RouterProvider, createBrowserRouter } from "react-router-dom";
import { LoginForm } from "./components/account/LoginForm";
import { RootLayout } from "./components/layout/RootLayout";
import { ProtectedRoute } from "./components/account/ProtectedRoute";
import { RoleRoute } from "./components/account/RoleRoute";
import { isAdmin, isModerator, isWorker } from "./utils/isModerator";
import { WithdrawnProductsPage } from "./components/products/Withdrawn/WithdrawnProductsPage";
import { StockHistoryPage } from "./components/admin/StockHistoryPage";
import { AccountProfile } from "./components/account/AccountProfile";
import { RegisterForm } from "./components/account/RegisterForm";
import { Cart } from "./components/order/Cart/Cart";
import { UserOrders } from "./components/order/UserOrders/UserOrders";
import {
  FailedCheckout,
  SuccessCheckout,
} from "./components/order/UserOrders/ChechoutResult";
import AddProductForm from "./components/products/Forms/AddProductForm";
import UpdateProductForm from "./components/products/Forms/UpdateProductForm";
import { TypesPage } from "./components/products/TypesManager/TypesPage";
import { UserProfile } from "./components/user/UserProfile";
import { UserListPage } from "./components/user/UserList";
import { AdminUserListPage } from "./components/user/AdminUserList";
import { ModerationOrders } from "./components/order/ModerationOrders/ModerationOrders";
import { ProductList } from "./components/products/ProductList/ProductList";
import { ProductDetails } from "./components/products/ProductDetails/ProductDetails";

const AppRoutes: React.FC = () => {
  const router = createBrowserRouter([
    {
      path: "/login",
      element: <LoginForm />,
    },
    {
      path: "/",
      element: <RootLayout />,
      children: [
        {
          index: true,
          element: <ProductList />,
        },
        {
          path: "/register",
          element: <RegisterForm />,
        },
        {
          path: "/products",
          element: <ProductList />,
        },
        {
          path: "/product/:id",
          element: <ProductDetails />,
        },
        {
          path: "/success-checkout",
          element: <SuccessCheckout />,
        },
        {
          path: "/failure-checkout",
          element: <FailedCheckout />,
        },
        {
          element: <ProtectedRoute />,
          children: [
            {
              path: "/profile",
              element: <AccountProfile />,
            },
            {
              path: "/cart",
              element: <Cart />,
            },
            {
              path: "/orders",
              element: <UserOrders />,
            },
            {
              path: "/user/:id",
              element: <UserProfile />,
            },
            {
              path: "/users",
              element: <UserListPage />,
            },
            {
              // сторінки модератора (адміністратор має ті самі права)
              element: <RoleRoute allow={isModerator} />,
              children: [
                {
                  path: "/product/add",
                  element: <AddProductForm />,
                },
                {
                  path: "/product/update/:id",
                  element: <UpdateProductForm />,
                },
                {
                  path: "/types",
                  element: <TypesPage />,
                },
                {
                  path: "/users/roles",
                  element: <AdminUserListPage />,
                },
                {
                  path: "/products/withdrawn",
                  element: <WithdrawnProductsPage />,
                },
              ],
            },
            {
              element: <RoleRoute allow={isAdmin} />,
              children: [
                {
                  path: "/history",
                  element: <StockHistoryPage />,
                },
              ],
            },
            {
              element: <RoleRoute allow={isWorker} />,
              children: [
                {
                  path: "/moderation/orders",
                  element: <ModerationOrders />,
                },
              ],
            },
          ],
        },
      ],
    },
  ]);

  return <RouterProvider router={router} />;
};

export default AppRoutes;
