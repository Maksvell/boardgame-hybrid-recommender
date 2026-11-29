import React from "react";
import { Box, TextField, Typography } from "@mui/material";
import { ProfileField } from "./ProfileField";
import { profileForm } from "../accountStyles";

interface ProfileFormProps {
  isEditing: boolean;
  user: {
    fullname: string;
    description: string;
    interests: string;
  };
  editedUser: {
    fullname: string;
    description: string;
    interests: string;
  };
  onInputChange: (e: React.ChangeEvent<HTMLInputElement>) => void;
  error?: string;
}

export const ProfileForm: React.FC<ProfileFormProps> = ({
  isEditing,
  user,
  editedUser,
  onInputChange,
  error,
}) => (
  <Box sx={profileForm.container}>
    {error && (
      <Typography color="error" variant="body2">
        {error}
      </Typography>
    )}
    {isEditing ? (
      <>
        <TextField
          fullWidth
          label="Full Name"
          name="fullname"
          value={editedUser.fullname}
          onChange={onInputChange}
        />
        <TextField
          fullWidth
          multiline
          rows={3}
          label="Description"
          name="description"
          value={editedUser.description}
          onChange={onInputChange}
        />
        <TextField
          fullWidth
          multiline
          rows={3}
          label="Interests"
          name="interests"
          value={editedUser.interests}
          onChange={onInputChange}
        />
      </>
    ) : (
      <>
        <ProfileField label="Full Name" value={user.fullname} />
        <ProfileField label="Description" value={user.description} />
        <ProfileField label="Interests" value={user.interests} />
      </>
    )}
  </Box>
);
