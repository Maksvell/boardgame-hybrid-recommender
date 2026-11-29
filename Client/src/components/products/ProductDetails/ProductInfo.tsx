import React from "react";
import { Stack, Typography, Chip, Box, IconButton } from "@mui/material";
import {
  Star as StarIcon,
  Business as PublisherIcon,
  Inventory as ProductTypeIcon,
  Palette as ThemeIcon,
  Delete,
  Edit,
} from "@mui/icons-material";
import { ProductInfo as ProductInfoType } from "../../../models/Product/ProductInfo";
import { AddToCartButton } from "../ProductList/AddToCartButton";
import { UserInfo } from "../../../models/Account/UserInfo";
import { isModerator } from "../../../utils/isModerator";
import { productInformation } from "./productDetailsStyles";

interface ProductInfoProps {
  product: ProductInfoType;
  user: UserInfo | null;
  onNavigate: (param: string, value: string) => void;
  onEdit: () => void;
  onDelete: () => void;
}

export const ProductInformation: React.FC<ProductInfoProps> = ({
  product,
  user,
  onNavigate,
  onEdit,
  onDelete,
}) => (
  <Stack spacing={2} sx={productInformation.mainStack}>
    <Stack direction="row" sx={productInformation.headerStack}>
      <Typography variant="h4" gutterBottom>
        {product.name}
      </Typography>
      {isModerator(user) && (
        <Box sx={productInformation.actionButtons}>
          <IconButton onClick={onEdit}>
            <Edit />
          </IconButton>
          <IconButton onClick={onDelete} color="error">
            <Delete />
          </IconButton>
        </Box>
      )}
    </Stack>

    <Typography variant="h5" color="primary">
      ${product.price.toFixed(2)}
    </Typography>
    <AddToCartButton product={product} variant="full" initialQuantity={1} />

    <Stack direction="row" alignItems="center" spacing={1}>
      <ProductTypeIcon color="primary" />
      <Chip
        label={`Type: ${product.productType}`}
        onClick={() => onNavigate("typeNames", product.productType)}
        clickable
        size="small"
        color="default"
        variant="outlined"
      />
    </Stack>

    {product.themes && product.themes.length > 0 && (
      <Box>
        <Stack direction="row" sx={productInformation.themesBox}>
          <ThemeIcon color="primary" />
          <Typography>Themes:</Typography>
        </Stack>
        <Stack direction="row" sx={productInformation.themesStack}>
          {product.themes.map((theme, index) => (
            <Chip
              key={index}
              label={theme}
              onClick={() => onNavigate("themeNames", theme)}
              clickable
              size="small"
              color="info"
              variant="outlined"
            />
          ))}
        </Stack>
      </Box>
    )}

    <Stack direction="row" sx={productInformation.stack}>
      <StarIcon color="warning" />
      <Typography>
        Rating: {product.rating.toFixed(2)}/5 ({product.amountOfReviews})
      </Typography>
    </Stack>

    {product.publisher && (
      <Stack direction="row" sx={productInformation.stack}>
        <PublisherIcon color="primary" />
        <Typography>Publisher: {product.publisher}</Typography>
      </Stack>
    )}

    <Typography>In Stock: {product.amount} available</Typography>
  </Stack>
);
