import React from "react";
import { Box, Typography } from "@mui/material";
import { profileHeader } from "../../account/accountStyles";

interface UserInfoHeaderProps {
  userName: string;
}

export const UserInfoHeader: React.FC<UserInfoHeaderProps> = ({ userName }) => (
  <Box sx={profileHeader.container}>
    <Typography variant="h4">{userName}'s Profile</Typography>
  </Box>
);
