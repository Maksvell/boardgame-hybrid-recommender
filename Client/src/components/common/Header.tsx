import React from "react";
import {
  AppBar,
  Toolbar,
  Typography,
  Button,
  Avatar,
  Box,
  IconButton,
  Menu,
  MenuItem,
} from "@mui/material";
import {
  Login,
  Logout,
  Person,
  PersonAdd,
  ShoppingBag,
} from "@mui/icons-material";
import { useNavigate } from "react-router-dom";
import { useDispatch, useSelector } from "react-redux";
import { RootState, AppDispatch } from "../../store/store";
import { logoutUser } from "../../store/authSlice";
import CartButton from "./CartButton";
import { header } from "./commonStyle";

export const Header: React.FC = () => {
  const { isAuthenticated, user } = useSelector(
    (state: RootState) => state.auth
  );
  const dispatch = useDispatch<AppDispatch>();
  const navigate = useNavigate();

  const [anchorEl, setAnchorEl] = React.useState<null | HTMLElement>(null);
  const open = Boolean(anchorEl);

  const handleLoginClick = () => {
    navigate("/login");
  };

  const handleRegisterClick = () => {
    navigate("/register");
  };

  const handleProfileClick = () => {
    navigate("/profile");
    setAnchorEl(null);
  };

  const handleOrdersClick = () => {
    navigate("/orders");
  };

  const handleMenuOpen = (event: React.MouseEvent<HTMLElement>) => {
    setAnchorEl(event.currentTarget);
  };

  const handleMenuClose = () => {
    setAnchorEl(null);
  };

  const handleLogout = () => {
    dispatch(logoutUser());
    navigate("/login");
    setAnchorEl(null);
  };

  const handleSiteNameClick = () => {
    navigate(`/products`);
  };

  const mainPhoto = user?.photos?.find((photo) => photo.isMain);

  return (
    <AppBar position="static" color="default" elevation={1}>
      <Toolbar>
        <Typography
          onClick={handleSiteNameClick}
          variant="h6"
          component="div"
          sx={header.siteName}
        >
          BoardGames
        </Typography>

        <CartButton />

        {!isAuthenticated ? (
          <Box sx={header.authButtons}>
            <Button
              variant="outlined"
              color="primary"
              startIcon={<PersonAdd />}
              onClick={handleRegisterClick}
            >
              Register
            </Button>
            <Button
              variant="contained"
              color="primary"
              startIcon={<Login />}
              onClick={handleLoginClick}
            >
              Login
            </Button>
          </Box>
        ) : (
          <Box sx={header.userSection}>
            <Typography variant="body1">
              {user?.userName || "username"}
            </Typography>

            <IconButton onClick={handleMenuOpen} size="small">
              <Avatar src={mainPhoto?.url} sx={header.avatar}>
                {user?.userName?.[0].toUpperCase()}
              </Avatar>
            </IconButton>

            <Menu
              anchorEl={anchorEl}
              open={open}
              onClose={handleMenuClose}
              transformOrigin={{ horizontal: "right", vertical: "top" }}
              anchorOrigin={{ horizontal: "right", vertical: "bottom" }}
            >
              <MenuItem onClick={handleProfileClick}>
                <Person sx={header.menuIcon} />
                Profile
              </MenuItem>
              <MenuItem onClick={handleOrdersClick}>
                <ShoppingBag sx={header.menuIcon} />
                Orders
              </MenuItem>
              <MenuItem onClick={handleLogout}>
                <Logout sx={header.menuIcon} />
                Logout
              </MenuItem>
            </Menu>
          </Box>
        )}
      </Toolbar>
    </AppBar>
  );
};
