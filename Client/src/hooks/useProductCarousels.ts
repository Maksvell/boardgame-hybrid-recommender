import { useEffect, useState } from "react";
import { Product } from "../models/Product/Product";
import { productService } from "../services/productService";

/** Схожі ігри для сторінки товару. */
export const useSimilarProducts = (productId: number | null, limit = 10) => {
  const [products, setProducts] = useState<Product[]>([]);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    if (!productId) return;
    let cancelled = false;
    setLoading(true);
    productService
      .getSimilarProducts(productId, limit)
      .then((data) => !cancelled && setProducts(data))
      .catch(() => !cancelled && setProducts([]))
      .finally(() => !cancelled && setLoading(false));
    return () => {
      cancelled = true;
    };
  }, [productId, limit]);

  return { products, loading };
};

/**
 * Нещодавно переглянуті ігри авторизованого користувача.
 * excludeId прибирає зі списку гру, сторінку якої користувач зараз переглядає.
 * reloadKey дозволяє перезавантажити список, коли перегляд щойно зафіксовано.
 */
export const useRecentlyViewed = (
  enabled: boolean,
  { limit = 10, excludeId, reloadKey }: { limit?: number; excludeId?: number; reloadKey?: unknown } = {}
) => {
  const [products, setProducts] = useState<Product[]>([]);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    if (!enabled) {
      setProducts([]);
      return;
    }
    let cancelled = false;
    setLoading(true);
    productService
      .getRecentlyViewed(limit + 1)
      .then((views) => {
        if (cancelled) return;
        const items = views.map((v) => v.product).filter((p) => p.id !== excludeId);
        setProducts(items.slice(0, limit));
      })
      .catch(() => !cancelled && setProducts([]))
      .finally(() => !cancelled && setLoading(false));
    return () => {
      cancelled = true;
    };
  }, [enabled, limit, excludeId, reloadKey]);

  return { products, loading };
};
