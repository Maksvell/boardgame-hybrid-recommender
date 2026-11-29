import { useState, useRef } from "react";
import { ProductInfo } from "../../models/Product/ProductInfo";
import { productService } from "../../services/productService";
import { getValidationErrorMessage } from "../../utils/errorHandling";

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
      // повідомлення валідатора сервера (наприклад, про недопустимі символи в назві файлу)
      setError(getValidationErrorMessage(error));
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
      setError(getValidationErrorMessage(error));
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
