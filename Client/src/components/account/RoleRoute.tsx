import React from "react";
import { Navigate, Outlet } from "react-router-dom";
import { useSelector } from "react-redux";
import { RootState } from "../../store/store";
import { UserInfo } from "../../models/Account/UserInfo";

interface RoleRouteProps {
  // перевірка ролі, наприклад isModerator або isAdmin з utils/isModerator
  allow: (user: UserInfo | null) => boolean;
}

// маршрут для персоналу: без потрібної ролі користувач повертається до каталогу
export const RoleRoute: React.FC<RoleRouteProps> = ({ allow }) => {
  const { user, isLoading } = useSelector((state: RootState) => state.auth);

  if (isLoading) {
    return <div>Loading...</div>;
  }

  return allow(user) ? <Outlet /> : <Navigate to="/products" replace />;
};
