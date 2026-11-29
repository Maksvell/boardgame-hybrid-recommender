import React from "react";
import { Box, Typography } from "@mui/material";
import { profileField } from "../accountStyles";

interface ProfileFieldProps {
  label: string;
  value: string;
}

export const ProfileField: React.FC<ProfileFieldProps> = ({ label, value }) => (
  <Box>
    <Typography variant="subtitle1" color="text.secondary">
      {label}
    </Typography>
    <Typography variant="body1" sx={profileField.text}>
      {value || `No ${label.toLowerCase()} provided`}
    </Typography>
  </Box>
);
