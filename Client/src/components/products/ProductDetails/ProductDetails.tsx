import React, { useState, useEffect } from "react";
import {
  Box,
  Typography,
  Stack,
  Card,
  Container,
  CircularProgress,
} from "@mui/material";
import { useParams, useNavigate } from "react-router-dom";
import { productService } from "../../../services/productService";
import { useSelector } from "react-redux";
import { ProductInfo } from "../../../models/Product/ProductInfo";
import { RootState } from "../../../store/store";
import { GameDetails } from "./Game/GameDetails";
import { GameFiles } from "./Game/GameFiles";
import { FullscreenPhotoDialog } from "./Photo/FullscreenPhotoDialog";
import { PhotoGallery } from "./Photo/PhotoGallery";
import { productDetails } from "./productDetailsStyles";
import { ProductInformation } from "./ProductInfo";
import { ProductNotFound } from "./ProductNotFound";
import { ReviewsSection } from "./Review/ReviewSection";
import { ProductCarousel } from "../ProductCarousel/ProductCarousel";
import {
  useRecentlyViewed,
  useSimilarProducts,
} from "../../../hooks/useProductCarousels";

export const ProductDetails: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const { user, isAuthenticated } = useSelector(
    (state: RootState) => state.auth
  );
  const [product, setProduct] = useState<ProductInfo | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [fullscreenPhoto, setFullscreenPhoto] = useState<string | null>(null);
  const [fullscreenIndex, setFullscreenIndex] = useState<number>(0);

  useEffect(() => {
    const fetchProductDetails = async () => {
      try {
        setLoading(true);
        setError(null);
        window.scrollTo({ top: 0, behavior: "smooth" });
        if (!id) throw new Error("Product ID is missing.");
        const productDetails = await productService.getProductById(Number(id));
        setProduct(productDetails);
      } catch (err: any) {
        console.error("Failed to fetch product details:", err);
        setError(err.message || "An unexpected error occurred.");
      } finally {
        setLoading(false);
      }
    };

    fetchProductDetails();
  }, [id]);

  const refreshProduct = async () => {
    try {
      if (!id) throw new Error("Product ID is missing.");
      const productDetails = await productService.getProductById(Number(id));
      setProduct(productDetails);
    } catch (err: any) {
      console.error("Failed to fetch product details:", err);
      setError(err.message || "An unexpected error occurred.");
    }
  };

  const productId = id ? Number(id) : null;
  const similar = useSimilarProducts(productId, 12);
  // перегляд фіксується сервером під час завантаження товару, тому список оновлюємо після нього
  const recentlyViewed = useRecentlyViewed(isAuthenticated, {
    limit: 10,
    excludeId: productId ?? undefined,
    reloadKey: product?.id,
  });

  const handleNavigate = (param: string, value: string) => {
    navigate({
      pathname: "/products",
      search: `?${param}=${encodeURIComponent(value)}`,
    });
  };

  const handleEditToggle = () => {
    navigate(`/product/update/${id}`);
  };

  const handleDelete = () => {
    productService.deleteProductById(Number(id));
    navigate(`/products`);
  };

  if (loading) {
    return (
      <Box sx={productDetails.loadingContainer}>
        <CircularProgress />
      </Box>
    );
  }

  if (error || !product) {
    return <ProductNotFound />;
  }

  const Description: React.FC = () => {
    return (
      <Card variant="outlined" sx={{ mb: 2, p: 2 }}>
        <Typography variant="h6" gutterBottom>
          Description
        </Typography>
        <Typography variant="body2">{product.description}</Typography>
      </Card>
    );
  };

  return (
    <Container maxWidth="lg" sx={productDetails.container}>
      <Stack direction={{ xs: "column", md: "row" }} spacing={4}>
        <Box sx={productDetails.leftBox}>
          <PhotoGallery
            photos={product.photos || []}
            onPhotoClick={(url, index) => {
              setFullscreenPhoto(url);
              setFullscreenIndex(index);
            }}
          />

          {product.description && product.gameInfo && <Description />}
        </Box>

        <Box sx={productDetails.rightBox}>
          <ProductInformation
            user={user}
            product={product}
            onNavigate={handleNavigate}
            onEdit={handleEditToggle}
            onDelete={handleDelete}
          />

          {product.description && !product.gameInfo && <Description />}

          {product.gameInfo && (
            <>
              <GameDetails
                gameInfo={product.gameInfo}
                onNavigate={handleNavigate}
              />
              <GameFiles files={product.gameInfo.gameFiles || []} />
            </>
          )}
        </Box>
      </Stack>

      <ProductCarousel
        title="Similar games"
        subtitle="Games with similar mechanics, themes and genres"
        products={similar.products}
        loading={similar.loading}
      />

      <ReviewsSection
        productId={Number(id)}
        onPhotoClick={(url, index) => {
          setFullscreenPhoto(url);
          setFullscreenIndex(index);
        }}
        onReviewChange={refreshProduct}
      />

      {isAuthenticated && (
        <ProductCarousel
          title="Recently viewed"
          products={recentlyViewed.products}
          loading={recentlyViewed.loading && recentlyViewed.products.length === 0}
        />
      )}

      <FullscreenPhotoDialog
        open={Boolean(fullscreenPhoto)}
        photo={fullscreenPhoto}
        onClose={() => setFullscreenPhoto(null)}
        onNavigate={(direction) => {
          if (!product?.photos) return;
          let newIndex = fullscreenIndex;
          if (direction === "prev") {
            newIndex =
              fullscreenIndex === 0
                ? product.photos.length - 1
                : fullscreenIndex - 1;
          } else {
            newIndex =
              fullscreenIndex === product.photos.length - 1
                ? 0
                : fullscreenIndex + 1;
          }
          setFullscreenIndex(newIndex);
          setFullscreenPhoto(product.photos[newIndex].url);
        }}
      />
    </Container>
  );
};
