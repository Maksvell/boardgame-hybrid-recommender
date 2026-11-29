import { useParams } from "react-router-dom";
import { Card, CardContent, Button, Typography, Stack } from "@mui/material";
import { validateProductType } from "../../../validation/productValidationShema";
import { ProductBasicInfo } from "./ProductBasicInfo";
import { ProductTypeSelector } from "./ProductTypeSelector";
import { GameInfoForm } from "./GameInfoForm";
import { ProductPhotos } from "./ProductPhotos";
import { ProductPhoto } from "../../../models/Product/ProductPhoto";
import { useProductData } from "../../../hooks/ProductForm/useProductData";
import { useProductForm } from "../../../hooks/ProductForm/useProductForm";
import { defaultGameInfo } from "../../../models/Product/GameInfo/DefaultGameInfo";
import { ProductFiles } from "./ProductFiles";
import { updateProductForm } from "./productFormsStyles";

export default function UpdateProductForm() {
  const { id } = useParams<{ id: string }>();

  const {
    productLoading,
    productTypes,
    themes,
    categories,
    genres,
    productData,
    setProductData,
  } = useProductData(Number(id));

  const { loading, formik } = useProductForm(
    Number(id),
    productData,
    productTypes,
    themes,
    genres,
    categories
  );

  const handlePhotosUpdate = (updatedPhotos: ProductPhoto[]) => {
    setProductData((prevData) =>
      prevData ? { ...prevData, photos: updatedPhotos } : null
    );
  };

  if (productLoading && loading) {
    return <Typography>Loading product details...</Typography>;
  }

  if (!productData) {
    return <Typography>Product not found</Typography>;
  }

  return (
    <Card sx={updateProductForm.card}>
      <CardContent>
        <Typography variant="h5" sx={updateProductForm.cardContent}>
          Update Product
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
              sx={updateProductForm.button}
            >
              {loading ? "Updating Product..." : "Update Product"}
            </Button>
          </Stack>
        </form>

        <ProductPhotos
          productId={Number(id)}
          photos={productData?.photos!}
          onPhotosUpdate={handlePhotosUpdate}
        />

        <ProductFiles
          productData={productData}
          setProductData={setProductData}
          showFileSection={validateProductType(
            productTypes,
            formik.values.productTypeId
          )}
        />
      </CardContent>
    </Card>
  );
}
