import React, { useState } from "react";
import { Container, Typography, Box, Paper } from "@mui/material";
import { useSelector, useDispatch } from "react-redux";
import { RootState, AppDispatch } from "../../store/store";
import { deleteUserAccount } from "../../store/authSlice";
import { useNavigate } from "react-router-dom";
import { DeleteAccountDialog } from "./AccountProfile/DeleteAccountDialog";
import { PhotoGallery } from "./AccountProfile/PhotoGallery";
import { ProfileForm } from "./AccountProfile/ProfileForm";
import { ProfileHeader } from "./AccountProfile/ProfileHeader";
import { UserAvatar } from "./AccountProfile/UserAvatar";
import { usePhotoManagement } from "../../hooks/usePhotoManagment";
import { useProfileForm } from "../../hooks/useProfileForm";
import { getErrorMessage } from "../../utils/errorHandling";
import { accountProfile } from "./accountStyles";

export const AccountProfile: React.FC = () => {
  const dispatch = useDispatch<AppDispatch>();
  const navigate = useNavigate();
  const {
    user,
    updateProfileLoading,
    deleteAccountLoading,
    deleteAccountError,
    photoUploadLoading,
  } = useSelector((state: RootState) => state.auth);

  const [openDeleteDialog, setOpenDeleteDialog] = useState(false);
  const [deleteError, setDeleteError] = useState("");

  const {
    isEditing,
    editedUser,
    error: profileError,
    handleInputChange,
    handleSave,
    handleEditToggle,
  } = useProfileForm({
    fullname: user?.fullname || "",
    description: user?.description || "",
    interests: user?.interests || "",
  });

  const {
    fileInputRef,
    error: photoError,
    handlePhotoUpload,
    handleSetMainPhoto,
    handleDeletePhoto,
    handleOpenPhotoUpload,
  } = usePhotoManagement();

  const handleOpenDeleteDialog = () => setOpenDeleteDialog(true);
  const handleCloseDeleteDialog = () => {
    setOpenDeleteDialog(false);
    setDeleteError("");
  };

  const handleDeleteAccount = async () => {
    try {
      await dispatch(deleteUserAccount()).unwrap();
      navigate("/login");
    } catch (error) {
      setDeleteError(getErrorMessage(error));
    }
  };

  if (!user) {
    return <Typography>No user data available</Typography>;
  }

  return (
    <Container maxWidth="md" sx={accountProfile.container}>
      <Paper elevation={3} sx={accountProfile.paper}>
        <ProfileHeader
          isEditing={isEditing}
          onEditToggle={handleEditToggle}
          onSave={handleSave}
          onDelete={handleOpenDeleteDialog}
          updateProfileLoading={updateProfileLoading}
        />

        <Box sx={accountProfile.contentBox}>
          <UserAvatar
            mainPhotoUrl={user.photos?.find((p) => p.isMain)?.url}
            userName={user.userName}
            email={user.email}
          />

          <ProfileForm
            isEditing={isEditing}
            user={{
              fullname: user.fullname || "",
              description: user.description || "",
              interests: user.interests || "",
            }}
            editedUser={editedUser}
            onInputChange={handleInputChange}
            error={profileError}
          />
        </Box>

        <PhotoGallery
          photos={user.photos || []}
          onPhotoUpload={handleOpenPhotoUpload}
          onSetMainPhoto={handleSetMainPhoto}
          onDeletePhoto={handleDeletePhoto}
          error={photoError}
          loading={photoUploadLoading}
        />

        <input
          type="file"
          ref={fileInputRef}
          style={accountProfile.hideFileInput}
          accept="image/*"
          onChange={handlePhotoUpload}
        />

        <DeleteAccountDialog
          open={openDeleteDialog}
          onClose={handleCloseDeleteDialog}
          onDelete={handleDeleteAccount}
          error={deleteError || deleteAccountError}
          loading={deleteAccountLoading}
        />
      </Paper>
    </Container>
  );
};
