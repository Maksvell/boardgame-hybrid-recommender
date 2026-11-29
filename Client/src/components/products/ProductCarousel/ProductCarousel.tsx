import React, { useRef } from "react";
import {
  Box,
  Divider,
  IconButton,
  Skeleton,
  Stack,
  Typography,
} from "@mui/material";
import {
  ChevronLeft as ChevronLeftIcon,
  ChevronRight as ChevronRightIcon,
} from "@mui/icons-material";
import { Product } from "../../../models/Product/Product";
import { ProductCard } from "../ProductList/ProductCard";
import { productCarousel } from "./productCarouselStyles";

interface ProductCarouselProps {
  title: string;
  subtitle?: string;
  products: Product[];
  loading?: boolean;
  /** Кількість карток-заглушок під час завантаження */
  placeholderCount?: number;
}

/**
 * Горизонтальна стрічка карток товарів. Використовується для блоків
 * «Similar games» і «Recently viewed». Якщо товарів немає, блок не показується.
 */
export const ProductCarousel: React.FC<ProductCarouselProps> = ({
  title,
  subtitle,
  products,
  loading = false,
  placeholderCount = 4,
}) => {
  const scrollRef = useRef<HTMLDivElement>(null);

  if (!loading && products.length === 0) return null;

  const scrollBy = (direction: -1 | 1) => {
    const node = scrollRef.current;
    if (!node) return;
    node.scrollBy({ left: direction * node.clientWidth * 0.8, behavior: "smooth" });
  };

  return (
    <Box component="section" sx={productCarousel.section}>
      <Box sx={productCarousel.header}>
        <Box>
          <Typography variant="h5" sx={productCarousel.title}>
            {title}
          </Typography>
          {subtitle && (
            <Typography variant="body2" color="text.secondary">
              {subtitle}
            </Typography>
          )}
        </Box>
        {!loading && products.length > 3 && (
          <Stack direction="row" spacing={1}>
            <IconButton aria-label="Scroll left" onClick={() => scrollBy(-1)} size="small">
              <ChevronLeftIcon />
            </IconButton>
            <IconButton aria-label="Scroll right" onClick={() => scrollBy(1)} size="small">
              <ChevronRightIcon />
            </IconButton>
          </Stack>
        )}
      </Box>
      <Divider sx={{ mb: 2 }} />

      <Box ref={scrollRef} sx={productCarousel.track}>
        {loading
          ? Array.from({ length: placeholderCount }).map((_, index) => (
              <Box key={index} sx={productCarousel.item}>
                <Skeleton variant="rectangular" height={200} sx={{ borderRadius: 1 }} />
                <Skeleton width="80%" sx={{ mt: 1 }} />
                <Skeleton width="40%" />
              </Box>
            ))
          : products.map((product) => (
              <Box key={product.id} sx={productCarousel.item}>
                <ProductCard product={product} />
              </Box>
            ))}
      </Box>
    </Box>
  );
};
