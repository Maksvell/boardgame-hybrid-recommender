import React from "react";
import { Box, Button, Typography } from "@mui/material";
import { AddAPhoto } from "@mui/icons-material";
import { PhotoGrid } from "../../common/PhotoGrid";
import { PhotoMenu } from "./PhotoMenu";
import { AccountPhoto } from "../../../models/Account/AccountPhoto";
import { ProductPhoto } from "../../../models/Product/ProductPhoto";
import { photoGallery } from "../accountStyles";

interface PhotoGalleryProps {
  photos: AccountPhoto[] | ProductPhoto[];
  onPhotoUpload: () => void;
  onSetMainPhoto: (photoId: number) => void;
  onDeletePhoto: (photoId: number) => void;
  error?: string;
  loading?: boolean;
}

export const PhotoGallery: React.FC<PhotoGalleryProps> = ({
  photos,
  onPhotoUpload,
  onSetMainPhoto,
  onDeletePhoto,
  error,
  loading,
}) => {
  const [menuAnchor, setMenuAnchor] = React.useState<null | HTMLElement>(null);
  const [selectedPhotoId, setSelectedPhotoId] = React.useState<number | null>(
    null
  );

  const handleMenuOpen = (
    event: React.MouseEvent<HTMLElement>,
    photoId: number
  ) => {
    setMenuAnchor(event.currentTarget);
    setSelectedPhotoId(photoId);
  };

  const handleMenuClose = () => {
    setMenuAnchor(null);
    setSelectedPhotoId(null);
  };

  return (
    <Box sx={photoGallery.container}>
      <Box sx={photoGallery.header}>
        <Typography variant="h6">Photos</Typography>
        <Button
          startIcon={<AddAPhoto />}
          variant="outlined"
          onClick={onPhotoUpload}
          disabled={loading}
        >
          Add Photo
        </Button>
      </Box>

      {error && (
        <Typography color="error" variant="body2" sx={photoGallery.errorText}>
          {error}
        </Typography>
      )}

      <PhotoGrid photos={photos} onMenuOpen={handleMenuOpen} />

      <PhotoMenu
        anchorEl={menuAnchor}
        selectedPhotoId={selectedPhotoId}
        mainPhotoId={photos.find((p) => p.isMain)?.id}
        onClose={handleMenuClose}
        onSetMain={() => {
          if (selectedPhotoId) onSetMainPhoto(selectedPhotoId);
          handleMenuClose();
        }}
        onDelete={() => {
          if (selectedPhotoId) onDeletePhoto(selectedPhotoId);
          handleMenuClose();
        }}
      />
    </Box>
  );
};
