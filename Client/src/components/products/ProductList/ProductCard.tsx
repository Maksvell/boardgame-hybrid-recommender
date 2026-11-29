import React from "react";
import { useNavigate } from "react-router-dom";
import {
  Box,
  Typography,
  Card,
  CardMedia,
  CardContent,
  Chip,
} from "@mui/material";
import RecommendIcon from "@mui/icons-material/Recommend";
import { Star as StarIcon } from "@mui/icons-material";
import { Product } from "../../../models/Product/Product";
import { AddToCartButton } from "./AddToCartButton";
import { productCard } from "./productListStyles";
("./AddToCartButton");

export const ProductCard: React.FC<{
  product: Product;
  isRecommended?: boolean;
}> = ({ product, isRecommended = false }) => {
  const navigate = useNavigate();

  const handleCardClick = (e: React.MouseEvent) => {
    if ((e.target as HTMLElement).closest(".cart-action")) {
      e.stopPropagation();
      return;
    }
    navigate(`/product/${product.id}`);
  };

  return (
    <Card
      onClick={handleCardClick}
      sx={{
        ...productCard.card,
        ...(isRecommended && {
          borderColor: "primary.main",
          boxShadow: "0 0 8px rgba(25, 118, 210, 0.5)",
        }),
      }}
    >
      <Box sx={productCard.mediaBox}>
        <CardMedia
          component="img"
          height="200"
          image={product.mainPhoto?.url || "/src/assets/default-game.webp"}
          alt={product.name}
          sx={productCard.cardMedia}
        />
        {product.rating !== null && product.rating !== undefined && (
          <Box sx={productCard.ratingBadge}>
            <StarIcon color="warning" sx={productCard.ratingIcon} />
            <Typography variant="body2" fontWeight="bold">
              {product.rating.toFixed(1)} ({product.amountOfReviews})
            </Typography>
          </Box>
        )}
        {isRecommended && (
          <Chip
            icon={<RecommendIcon />}
            label="Recommended"
            color="primary"
            sx={{
              position: "absolute",
              top: 8,
              left: 8,
              zIndex: 1,
            }}
          />
        )}
      </Box>
      <CardContent sx={productCard.content}>
        <Typography gutterBottom variant="h6" component="div" noWrap>
          {product.name}
        </Typography>
        <Box sx={productCard.priceActionBox}>
          <Typography variant="h6" color="primary">
            ${product.price.toFixed(2)}
          </Typography>
          <Box className="cart-action">
            <AddToCartButton product={product} variant="compact" />
          </Box>
        </Box>
        <Box sx={productCard.infoBox}>
          {product.amountOfPlayers && (
            <Typography variant="body2">
              Players: {product.amountOfPlayers}
            </Typography>
          )}
          {product.ageLimit && (
            <Typography variant="body2">Age: {product.ageLimit}</Typography>
          )}
        </Box>
      </CardContent>
    </Card>
  );
};
