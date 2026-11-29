import React from "react";
import { Box } from "@mui/material";
import { ProfileField } from "../../account/AccountProfile/ProfileField";
import { profileForm } from "../../account/accountStyles";

interface UserDetailsProps {
  fullname: string;
  description: string;
  interests: string;
}

export const UserDetails: React.FC<UserDetailsProps> = ({
  fullname,
  description,
  interests,
}) => (
  <Box sx={profileForm.container}>
    <ProfileField label="Full Name" value={fullname} />
    <ProfileField label="Description" value={description} />
    <ProfileField label="Interests" value={interests} />
  </Box>
);
