import React, { useState } from "react";
import { Box, Card, CardMedia, Stack } from "@mui/material";
import { ProductPhoto } from "../../../../models/Product/ProductPhoto";
import { productPhotoGallery } from "../productDetailsStyles";

interface PhotoGalleryProps {
  photos: ProductPhoto[];
  onPhotoClick: (url: string, index: number) => void;
}

export const PhotoGallery: React.FC<PhotoGalleryProps> = ({
  photos,
  onPhotoClick,
}) => {
  const [currentPhotoUrl, setCurrentPhotoUrl] = useState<string>(
    photos.find((photo) => photo.isMain)?.url ||
      photos[0]?.url ||
      "/src/assets/default-game.webp"
  );

  const handlePhotoHover = (photoUrl: string) => {
    setCurrentPhotoUrl(photoUrl);
  };

  return (
    <Box sx={productPhotoGallery.mainContainer}>
      <Card sx={productPhotoGallery.mainCard}>
        <CardMedia
          component="img"
          alt="Product"
          image={currentPhotoUrl}
          sx={productPhotoGallery.mainImage}
          onClick={() =>
            onPhotoClick(
              currentPhotoUrl,
              photos.findIndex((p) => p.url === currentPhotoUrl) || 0
            )
          }
        />
      </Card>

      <Stack direction="row" spacing={1} sx={productPhotoGallery.thumbnailContainer}>
        {photos.map((photo, index) => (
          <Card
            key={photo.id}
            sx={productPhotoGallery.thumbnailCard(
              currentPhotoUrl === photo.url
            )}
            onMouseEnter={() => handlePhotoHover(photo.url)}
            onClick={() => onPhotoClick(photo.url, index)}
          >
            <CardMedia
              component="img"
              image={photo.url}
              alt={`Product photo ${photo.id}`}
              sx={productPhotoGallery.thumbnailImage}
            />
          </Card>
        ))}
      </Stack>
    </Box>
  );
};
