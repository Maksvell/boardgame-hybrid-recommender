import {
  Autocomplete,
  FormControl,
  InputLabel,
  MenuItem,
  Select,
  TextField,
} from "@mui/material";
import { GetProductType } from "../../../models/Product/ProductType/GetProductType";
import { GetTheme } from "../../../models/Product/Theme/GetTheme";

interface ProductTypeSelectorProps {
  formik: any;
  productTypes: GetProductType[];
  themes: GetTheme[];
  onProductTypeChange: (event: any) => void;
}

export const ProductTypeSelector = ({
  formik,
  productTypes,
  themes,
  onProductTypeChange,
}: ProductTypeSelectorProps) => {
  return (
    <>
      <FormControl
        required
        error={
          formik.touched.productTypeId && Boolean(formik.errors.productTypeId)
        }
      >
        <InputLabel>Product Type</InputLabel>
        <Select
          name="productTypeId"
          value={formik.values.productTypeId}
          onChange={onProductTypeChange}
          label="Product Type"
        >
          {productTypes.map((type) => (
            <MenuItem key={type.id} value={type.id}>
              {type.name}
            </MenuItem>
          ))}
        </Select>
      </FormControl>

      <Autocomplete
        multiple
        options={themes}
        getOptionLabel={(theme) => theme.name}
        value={themes.filter((theme) =>
          formik.values.themeIds.includes(theme.id)
        )}
        onChange={(_, newValue) => {
          formik.setFieldValue(
            "themeIds",
            newValue.map((theme) => theme.id)
          );
        }}
        renderInput={(params) => (
          <TextField
            {...params}
            label="Themes"
            error={formik.touched.themeIds && Boolean(formik.errors.themeIds)}
            helperText={
              formik.touched.themeIds && (formik.errors.themeIds as string)
            }
          />
        )}
      />
    </>
  );
};
