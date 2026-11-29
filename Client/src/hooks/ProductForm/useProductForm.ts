import { useFormik } from "formik";
import { useNavigate } from "react-router-dom";
import {
  productValidationSchema,
  validateProductType,
} from "../../validation/productValidationShema";
import { UpdateProduct } from "../../models/Product/UpdateProduct";
import { useState } from "react";
import { GetCategory } from "../../models/Product/GameInfo/Category/GetCategory";
import { GetGenre } from "../../models/Product/GameInfo/Genre/GetGenre";
import { ProductInfo } from "../../models/Product/ProductInfo";
import { GetProductType } from "../../models/Product/ProductType/GetProductType";
import { GetTheme } from "../../models/Product/Theme/GetTheme";
import { UpdateGameInfo } from "../../models/Product/GameInfo/UpdateGameInfo";
import { productService } from "../../services/productService";
import { defaultGameInfo } from "../../models/Product/GameInfo/DefaultGameInfo";

export const useProductForm = (
  id: number,
  productData: ProductInfo | null,
  productTypes: GetProductType[],
  themes: GetTheme[],
  genres: GetGenre[],
  categories: GetCategory[]
) => {
  const navigate = useNavigate();
  const [loading, setLoading] = useState(false);

  const formik = useFormik({
    enableReinitialize: true,
    initialValues: {
      name: productData?.name || "",
      price: productData?.price.toString() || "",
      amount: productData?.amount.toString() || "",
      description: productData?.description || "",
      publisher: productData?.publisher || "",
      productTypeId: productData
        ? productTypes.find((pt) => pt.name === productData.productType)?.id ||
          0
        : 0,
      themeIds:
        productData?.themes?.map(
          (theme) => themes.find((t) => t.name === theme)?.id || 0
        ) || [],
      gameInfo: productData?.gameInfo
        ? {
            minAmountOfPlayers:
              productData.gameInfo.amountOfPlayers?.split("-")[0] || "",
            maxAmountOfPlayers:
              productData.gameInfo.amountOfPlayers?.split("-")[1] != undefined
                ? productData.gameInfo.amountOfPlayers?.split("-")[1]
                : productData.gameInfo.amountOfPlayers?.split("-")[0] || "",
            timeOfGame: productData.gameInfo.timeOfGame || "",
            ageLimit: productData.gameInfo.ageLimit?.replace("+", "") || "",
            author: productData.gameInfo.author || "",
            composition: productData.gameInfo.composition || "",
            genreIds:
              productData.gameInfo.genres?.map(
                (genre) => genres.find((g) => g.name === genre)?.id || 0
              ) || [],
            categoryIds:
              productData.gameInfo.categories?.map(
                (category) =>
                  categories.find((c) => c.name === category)?.id || 0
              ) || [],
          }
        : defaultGameInfo,
    },
    validationSchema: productValidationSchema,
    onSubmit: async (values) => {
      setLoading(true);
      try {
        const isGameType = validateProductType(
          productTypes,
          values.productTypeId
        );

        const changes: UpdateProduct["changes"] = {};

        values.name !== productData?.name && (changes.name = values.name);
        Number(values.price) !== productData?.price &&
          (changes.price = Number(values.price));
        Number(values.amount) !== productData?.amount &&
          (changes.amount = Number(values.amount));
        values.description !== productData?.description &&
          (changes.description = values.description || null);
        values.publisher !== productData?.publisher &&
          (changes.publisher = values.publisher || null);

        values.productTypeId !==
          productTypes.find((pt) => pt.name === productData?.productType)?.id &&
          (changes.productTypeId = Number(values.productTypeId));

        const addedThemeIds = values.themeIds.filter(
          (themeId) =>
            !productData?.themes
              ?.map((theme) => themes.find((t) => t.name === theme)?.id)
              .includes(themeId)
        );
        const deletedThemeIds =
          productData?.themes
            ?.map((theme) => themes.find((t) => t.name === theme)?.id)
            .filter(
              (themeId): themeId is number =>
                themeId !== undefined && !values.themeIds.includes(themeId)
            ) || [];

        addedThemeIds.length > 0 && (changes.addedThemeIds = addedThemeIds);
        deletedThemeIds.length > 0 &&
          (changes.deletedThemeIds = deletedThemeIds);

        if (isGameType && productData?.gameInfo) {
          const gameInfoChanges: UpdateGameInfo["changes"] = {};
          const currentGameInfo = values.gameInfo;
          const originalGameInfo = productData.gameInfo;

          const originalAmount = originalGameInfo.amountOfPlayers;
          let [originalMin, originalMax] = originalAmount?.includes("-")
            ? originalAmount.split("-").map(Number)
            : [Number(originalAmount), Number(originalAmount)];

          Number(currentGameInfo.minAmountOfPlayers) !== originalMin &&
            (gameInfoChanges.minAmountOfPlayers = Number(
              currentGameInfo.minAmountOfPlayers
            ));

          Number(currentGameInfo.maxAmountOfPlayers) !== originalMax &&
            (gameInfoChanges.maxAmountOfPlayers = Number(
              currentGameInfo.maxAmountOfPlayers
            ));

          currentGameInfo.timeOfGame !== originalGameInfo.timeOfGame &&
            (gameInfoChanges.timeOfGame = currentGameInfo.timeOfGame || null);

          Number(currentGameInfo.ageLimit) !==
            Number(originalGameInfo.ageLimit?.replace("+", "")) &&
            (gameInfoChanges.ageLimit = Number(currentGameInfo.ageLimit));

          currentGameInfo.author !== originalGameInfo.author &&
            (gameInfoChanges.author = currentGameInfo.author || null);

          currentGameInfo.composition !== originalGameInfo.composition &&
            (gameInfoChanges.composition = currentGameInfo.composition || null);

          const addedGenreIds = currentGameInfo.genreIds.filter(
            (genreId) =>
              !originalGameInfo.genres
                ?.map((genre) => genres.find((g) => g.name === genre)?.id)
                .includes(genreId)
          );
          const deletedGenreIds =
            originalGameInfo.genres
              ?.map((genre) => genres.find((g) => g.name === genre)?.id)
              .filter(
                (genreId): genreId is number =>
                  genreId !== undefined &&
                  !currentGameInfo.genreIds.includes(genreId)
              ) || [];

          addedGenreIds.length > 0 &&
            (gameInfoChanges.addedGenreIds = addedGenreIds);
          deletedGenreIds.length > 0 &&
            (gameInfoChanges.deletedGenreIds = deletedGenreIds);

          const addedCategoryIds = currentGameInfo.categoryIds.filter(
            (categoryId) =>
              !originalGameInfo.categories
                ?.map(
                  (category) => categories.find((c) => c.name === category)?.id
                )
                .includes(categoryId)
          );
          const deletedCategoryIds =
            originalGameInfo.categories
              ?.map(
                (category) => categories.find((c) => c.name === category)?.id
              )
              .filter(
                (categoryId): categoryId is number =>
                  categoryId !== undefined &&
                  !currentGameInfo.categoryIds.includes(categoryId)
              ) || [];

          addedCategoryIds.length > 0 &&
            (gameInfoChanges.addedCategoryIds = addedCategoryIds);
          deletedCategoryIds.length > 0 &&
            (gameInfoChanges.deletedCategoryIds = deletedCategoryIds);

          Object.keys(gameInfoChanges).length > 0 &&
            (changes.gameInfo = {
              id: productData.gameInfo.id,
              changes: gameInfoChanges,
            });
        }

        if (Object.keys(changes).length > 0) {
          const updateData: UpdateProduct = {
            id: Number(id),
            changes,
          };
          await productService.updateProduct(updateData);
        }
        navigate("/products");
      } catch (error) {
        console.error("Error updating product:", error);
      } finally {
        setLoading(false);
      }
    },
  });

  return { formik, loading };
};
