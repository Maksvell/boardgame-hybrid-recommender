import { useState, useEffect } from "react";
import { useNavigate } from "react-router-dom";
import { useFormik } from "formik";
import { Card, CardContent, Button, Typography, Stack } from "@mui/material";
import { productTypeService } from "../../../services/productTypeService";
import { categoryService } from "../../../services/categoryService";
import { genreService } from "../../../services/genreService";
import { productService } from "../../../services/productService";
import { themeService } from "../../../services/themeService";
import { GetProductType } from "../../../models/Product/ProductType/GetProductType";
import { GetTheme } from "../../../models/Product/Theme/GetTheme";
import { GetCategory } from "../../../models/Product/GameInfo/Category/GetCategory";
import { GetGenre } from "../../../models/Product/GameInfo/Genre/GetGenre";
import { SetProduct } from "../../../models/Product/SetProduct";
import {
  productValidationSchema,
  validateProductType,
} from "../../../validation/productValidationShema";
import { ProductBasicInfo } from "./ProductBasicInfo";
import { ProductTypeSelector } from "./ProductTypeSelector";
import { GameInfoForm } from "./GameInfoForm";
import { defaultGameInfo } from "../../../models/Product/GameInfo/DefaultGameInfo";
import { addProductForm } from "./productFormsStyles";

export default function AddProductForm() {
  const navigate = useNavigate();
  const [loading, setLoading] = useState(false);
  const [productTypes, setProductTypes] = useState<GetProductType[]>([]);
  const [themes, setThemes] = useState<GetTheme[]>([]);
  const [categories, setCategories] = useState<GetCategory[]>([]);
  const [genres, setGenres] = useState<GetGenre[]>([]);

  useEffect(() => {
    const fetchData = async () => {
      try {
        const [productTypesData, themesData, categoriesData, genresData] =
          await Promise.all([
            productTypeService.getProductTypes(),
            themeService.getThemes(),
            categoryService.getCategories(),
            genreService.getGenres(),
          ]);

        setProductTypes(productTypesData);
        setThemes(themesData);
        setCategories(categoriesData);
        setGenres(genresData);
      } catch (error) {
        console.error("Error fetching data:", error);
      }
    };

    fetchData();
  }, []);

  const formik = useFormik({
    initialValues: {
      name: "",
      price: "",
      amount: "",
      description: "",
      publisher: "",
      productTypeId: 0,
      themeIds: [] as number[],
      gameInfo: defaultGameInfo,
    },
    validationSchema: productValidationSchema,
    onSubmit: async (values) => {
      setLoading(true);

      try {
        const isGameType = validateProductType(
          productTypes,
          values.productTypeId
        );

        const submitData: SetProduct = {
          ...values,
          price: Number(values.price),
          amount: Number(values.amount),
          productTypeId: Number(values.productTypeId),
          themeIds: values.themeIds ?? [],
          gameInfo: isGameType
            ? {
                minAmountOfPlayers:
                  Number(values.gameInfo.minAmountOfPlayers) || 0,
                maxAmountOfPlayers:
                  Number(values.gameInfo.maxAmountOfPlayers) || 0,
                ageLimit: Number(values.gameInfo.ageLimit) || 0,
                timeOfGame: values.gameInfo.timeOfGame || "",
                author: values.gameInfo.author || "",
                composition: values.gameInfo.composition || "",
                genreIds: values.gameInfo.genreIds ?? [],
                categoryIds: values.gameInfo.categoryIds ?? [],
              }
            : null,
        };

        await productService.addProduct(submitData);
        navigate("/products");
      } catch (error) {
        console.error("Error adding product:", error);
      } finally {
        setLoading(false);
      }
    },
  });

  return (
    <Card sx={addProductForm.card}>
      <CardContent>
        <Typography variant="h5" sx={addProductForm.cardContent}>
          Add New Product
        </Typography>

        <form onSubmit={formik.handleSubmit}>
          <Stack spacing={3}>
            <ProductBasicInfo formik={formik} />

            <ProductTypeSelector
              formik={formik}
              productTypes={productTypes}
              themes={themes}
              onProductTypeChange={(e) => {
                formik.handleChange(e);
                const isGameType = validateProductType(
                  productTypes,
                  Number(e.target.value)
                );
                if (!isGameType) {
                  formik.setFieldValue("gameInfo", defaultGameInfo);
                }
              }}
            />

            {validateProductType(productTypes, formik.values.productTypeId) && (
              <GameInfoForm
                formik={formik}
                categories={categories}
                genres={genres}
              />
            )}

            <Button
              type="submit"
              variant="contained"
              color="primary"
              disabled={loading}
              sx={addProductForm.button}
            >
              {loading ? "Adding Product..." : "Add Product"}
            </Button>
          </Stack>
        </form>
      </CardContent>
    </Card>
  );
}
