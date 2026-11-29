import React, { useState } from "react";
import { AddAPhoto } from "@mui/icons-material";
import { Box, Typography, Button, MenuItem, Menu } from "@mui/material";
import { ProductPhoto } from "../../../models/Product/ProductPhoto";
import { usePhotoUpload } from "../../../hooks/ProductForm/usePhotoUpload";
import { PhotoGrid } from "../../common/PhotoGrid";
import { productPhotos } from "./productFormsStyles";

interface ProductPhotosProps {
  productId: number;
  photos: ProductPhoto[];
  onPhotosUpdate: (updatedPhotos: ProductPhoto[]) => void;
}

export const ProductPhotos = ({
  productId,
  photos,
  onPhotosUpdate,
}: ProductPhotosProps) => {
  const [photoAnchorEl, setPhotoAnchorEl] = useState<null | HTMLElement>(null);
  const [selectedPhotoId, setSelectedPhotoId] = useState<number | null>(null);

  const {
    loading,
    error,
    fileInputRef,
    handleUpload,
    handleDelete,
    handleSetMain,
  } = usePhotoUpload(productId, onPhotosUpdate);

  const handlePhotoMenuOpen = (
    event: React.MouseEvent<HTMLElement>,
    photoId: number
  ) => {
    setPhotoAnchorEl(event.currentTarget);
    setSelectedPhotoId(photoId);
  };

  const handlePhotoMenuClose = () => {
    setPhotoAnchorEl(null);
    setSelectedPhotoId(null);
  };

  const handleOpenPhotoUpload = () => {
    fileInputRef.current?.click();
  };

  const handleFileSelect = (event: React.ChangeEvent<HTMLInputElement>) => {
    const file = event.target.files?.[0];
    if (file) {
      handleUpload(file);
    }
  };

  return (
    <Box sx={productPhotos.container}>
      <Box sx={productPhotos.headerBox}>
        <Typography variant="h6">Product Photos</Typography>
        <Button
          startIcon={<AddAPhoto />}
          variant="outlined"
          onClick={handleOpenPhotoUpload}
          disabled={loading}
        >
          Add Photo
        </Button>
        <input
          type="file"
          ref={fileInputRef}
          style={{ display: "none" }}
          accept="image/*"
          onChange={handleFileSelect}
        />
      </Box>

      {error && (
        <Typography color="error" variant="body2" sx={productPhotos.errorText}>
          {error}
        </Typography>
      )}

      <PhotoGrid photos={photos} onMenuOpen={handlePhotoMenuOpen} />

      <Menu
        anchorEl={photoAnchorEl}
        open={Boolean(photoAnchorEl)}
        onClose={handlePhotoMenuClose}
      >
        {photos?.find((p) => p.id === selectedPhotoId)?.isMain === false && (
          <MenuItem
            onClick={() => selectedPhotoId && handleSetMain(selectedPhotoId)}
          >
            Set as Main Photo
          </MenuItem>
        )}
        <MenuItem
          onClick={() => selectedPhotoId && handleDelete(selectedPhotoId)}
          sx={{ color: "error.main" }}
        >
          Delete Photo
        </MenuItem>
      </Menu>
    </Box>
  );
};
