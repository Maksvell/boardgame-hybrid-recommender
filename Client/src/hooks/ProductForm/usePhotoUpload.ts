import { useState, useRef } from "react";
import { ProductPhoto } from "../../models/Product/ProductPhoto";
import { productService } from "../../services/productService";

export const usePhotoUpload = (
  productId: number,
  onUpdate: (photos: ProductPhoto[]) => void
) => {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const fileInputRef = useRef<HTMLInputElement>(null);

  const handleUpload = async (file: File) => {
    setLoading(true);
    try {
      await productService.addPhoto(productId, file);
      const updatedProduct = await productService.getProductById(productId);
      onUpdate(updatedProduct.photos);
      setError(null);
    } catch (error) {
      setError(
        error instanceof Error ? error.message : "Error uploading photo"
      );
    } finally {
      setLoading(false);
    }
  };

  const handleDelete = async (photoId: number) => {
    try {
      await productService.deletePhoto(productId, photoId);
      const updatedProduct = await productService.getProductById(productId);
      onUpdate(updatedProduct.photos);
      setError(null);
    } catch (error) {
      setError(error instanceof Error ? error.message : "Error deleting photo");
    }
  };

  const handleSetMain = async (photoId: number) => {
    try {
      await productService.setMainPhoto(productId, photoId);
      const updatedProduct = await productService.getProductById(productId);
      onUpdate(updatedProduct.photos);
      setError(null);
    } catch (error) {
      setError(
        error instanceof Error ? error.message : "Error setting main photo"
      );
    }
  };

  return {
    loading,
    error,
    fileInputRef,
    handleUpload,
    handleDelete,
    handleSetMain,
  };
};
