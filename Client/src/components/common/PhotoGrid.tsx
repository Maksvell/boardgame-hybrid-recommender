import { Box } from "@mui/material";
import { AccountPhoto } from "../../models/Account/AccountPhoto";
import { PhotoCard } from "./PhotoCard";
import { ProductPhoto } from "../../models/Product/ProductPhoto";
import { photoGrid } from "./commonStyle";

interface PhotoGridProps {
  photos: AccountPhoto[] | ProductPhoto[];
  onMenuOpen?: (event: React.MouseEvent<HTMLElement>, photoId: number) => void;
  viewOnly?: boolean;
}

export const PhotoGrid: React.FC<PhotoGridProps> = ({
  photos,
  onMenuOpen = () => {},
  viewOnly = false,
}) => (
  <Box sx={photoGrid.container}>
    {photos.map((photo) => (
      <PhotoCard
        key={photo.id}
        photo={photo}
        onMenuOpen={onMenuOpen}
        viewOnly={viewOnly}
      />
    ))}
  </Box>
);
