import React from "react";
import { Box, Typography } from "@mui/material";
import { PhotoGrid } from "../../common/PhotoGrid";
import { AccountPhoto } from "../../../models/Account/AccountPhoto";
import { photoGallery } from "../../account/accountStyles";

interface UserPhotoGalleryProps {
  photos: AccountPhoto[];
}

export const UserPhotoGallery: React.FC<UserPhotoGalleryProps> = ({
  photos,
}) => {
  return (
    <Box sx={photoGallery.container}>
      <Box sx={photoGallery.header}>
        <Typography variant="h6">Photos</Typography>
      </Box>

      {photos.length === 0 ? (
        <Typography variant="body2" color="text.secondary">
          No photos available
        </Typography>
      ) : (
        <PhotoGrid photos={photos} viewOnly={true} />
      )}
    </Box>
  );
};
