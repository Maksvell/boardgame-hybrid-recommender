import React from "react";
import { Box, Typography, IconButton } from "@mui/material";
import { Edit, Save, Cancel, Delete } from "@mui/icons-material";
import { profileHeader } from "../accountStyles";

interface ProfileHeaderProps {
  isEditing: boolean;
  onEditToggle: () => void;
  onSave: () => void;
  onDelete: () => void;
  updateProfileLoading: boolean;
}

export const ProfileHeader: React.FC<ProfileHeaderProps> = ({
  isEditing,
  onEditToggle,
  onSave,
  onDelete,
  updateProfileLoading,
}) => (
  <Box sx={profileHeader.container}>
    <Typography variant="h4">Profile</Typography>

    {!isEditing ? (
      <Box sx={profileHeader.buttonGroup}>
        <IconButton onClick={onEditToggle}>
          <Edit />
        </IconButton>
        <IconButton color="error" onClick={onDelete}>
          <Delete />
        </IconButton>
      </Box>
    ) : (
      <Box>
        <IconButton
          onClick={onSave}
          color="primary"
          disabled={updateProfileLoading}
        >
          <Save />
        </IconButton>
        <IconButton onClick={onEditToggle} color="error">
          <Cancel />
        </IconButton>
      </Box>
    )}
  </Box>
);
