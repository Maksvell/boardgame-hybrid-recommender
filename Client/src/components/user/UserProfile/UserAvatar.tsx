import React from "react";
import { Box, Avatar, Typography } from "@mui/material";
import { userAvatar } from "../../account/accountStyles";

interface UserAvatarProps {
  mainPhotoUrl?: string;
  userName: string;
  email: string;
}

export const UserAvatar: React.FC<UserAvatarProps> = ({
  mainPhotoUrl,
  userName,
  email,
}) => (
  <Box sx={userAvatar.container}>
    <Avatar src={mainPhotoUrl} alt={userName} sx={userAvatar.avatar}>
      {userName[0].toUpperCase()}
    </Avatar>
    <Typography variant="h6">{userName}</Typography>
    <Typography variant="subtitle1" color="text.secondary">
      {email}
    </Typography>
  </Box>
);
