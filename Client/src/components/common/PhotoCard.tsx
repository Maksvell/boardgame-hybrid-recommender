import { MoreVert } from "@mui/icons-material";
import { Paper, Typography, IconButton, CardMedia } from "@mui/material";
import { ProductPhoto } from "../../models/Product/ProductPhoto";
import { AccountPhoto } from "../../models/Account/AccountPhoto";
import { photoCard } from "./commonStyle";

interface PhotoCardProps {
  photo: ProductPhoto | AccountPhoto;
  onMenuOpen: (event: React.MouseEvent<HTMLElement>, photoId: number) => void;
  viewOnly?: boolean;
}

export const PhotoCard = ({
  photo,
  onMenuOpen,
  viewOnly = false,
}: PhotoCardProps) => (
  <Paper elevation={2} sx={photoCard.paper(photo.isMain)}>
    <CardMedia
      component="img"
      image={photo.url}
      alt={`Photo ${photo.id}`}
      sx={photoCard.image}
    />
    {photo.isMain && (
      <Typography variant="caption" sx={photoCard.mainLabel}>
        Main Photo
      </Typography>
    )}
    {!viewOnly && (
      <IconButton
        size="small"
        sx={photoCard.menuButton}
        onClick={(e) => onMenuOpen(e, photo.id)}
      >
        <MoreVert />
      </IconButton>
    )}
  </Paper>
);
