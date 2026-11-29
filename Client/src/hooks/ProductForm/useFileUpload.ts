import { useState, useRef } from "react";
import { ProductInfo } from "../../models/Product/ProductInfo";
import { productService } from "../../services/productService";

export const useFileUpload = (
  productId: number,
  onUpdate: (data: ProductInfo) => void
) => {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const fileInputRef = useRef<HTMLInputElement>(null);

  const handleUpload = async (file: File, fileName: string) => {
    setLoading(true);
    try {
      await productService.addFile(productId, { name: fileName, file });
      const updatedProduct = await productService.getProductById(productId);
      onUpdate(updatedProduct);
      setError(null);
      return true;
    } catch (error) {
      setError(error instanceof Error ? error.message : "Error uploading file");
      return false;
    } finally {
      setLoading(false);
    }
  };

  const handleDelete = async (fileId: number) => {
    try {
      await productService.deleteFile(productId, fileId);
      const updatedProduct = await productService.getProductById(productId);
      onUpdate(updatedProduct);
      setError(null);
    } catch (error) {
      setError(error instanceof Error ? error.message : "Error deleting file");
    }
  };

  return {
    loading,
    error,
    fileInputRef,
    handleUpload,
    handleDelete,
  };
};
