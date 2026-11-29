import { Stack, Box, Typography, Divider } from "@mui/material";
import { Product } from "../../../models/Product/Product";
import { productGrid } from "./productListStyles";

interface ProductGridProps {
  products: Product[];
  ProductCard: React.ComponentType<{
    product: Product;
    isRecommended?: boolean;
  }>;
  recommendedProducts?: boolean;
}

export const ProductGrid: React.FC<ProductGridProps> = ({
  products,
  ProductCard,
  recommendedProducts = false,
}) => {
  if (!products || products.length === 0) {
    return (
      <Typography variant="h6" sx={productGrid.errorText}>
        No products found
      </Typography>
    );
  }

  const recommendationCount = recommendedProducts
    ? Math.min(5, products.length)
    : 0;

  return (
    <Box>
      {recommendedProducts && (
        <Box sx={{ mb: 2 }}>
          <Typography variant="h5" sx={{ fontWeight: "bold", mb: 1 }}>
            Recommended For You
          </Typography>
          <Divider sx={{ mb: 2 }} />
        </Box>
      )}

      <Stack direction="row" sx={productGrid.container}>
        {products.map((product, index) => (
          <Box key={product.id} sx={productGrid.itemBox}>
            <ProductCard
              product={product}
              isRecommended={index < recommendationCount}
            />
          </Box>
        ))}
      </Stack>
    </Box>
  );
};
