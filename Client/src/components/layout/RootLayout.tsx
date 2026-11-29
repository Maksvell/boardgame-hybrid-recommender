import React from "react";
import { Outlet } from "react-router-dom";
import { Header } from "../common/Header";
import { Box } from "@mui/material";
import NavigationPanel from "../common/NavigationPanel";

export const RootLayout: React.FC = () => {
  return (
    <Box>
      <Header />
      <NavigationPanel />
      <Outlet />
    </Box>
  );
};
