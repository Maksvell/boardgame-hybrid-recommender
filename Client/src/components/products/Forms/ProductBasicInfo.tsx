import { InputAdornment, Stack, TextField } from "@mui/material";

interface ProductBasicInfoProps {
  formik: any;
}

export const ProductBasicInfo = ({ formik }: ProductBasicInfoProps) => {
  return (
    <Stack spacing={3}>
      <TextField
        required
        label="Name"
        name="name"
        value={formik.values.name}
        onChange={formik.handleChange}
        error={formik.touched.name && Boolean(formik.errors.name)}
        helperText={formik.touched.name && formik.errors.name}
      />

      <Stack direction="row" spacing={2}>
        <TextField
          required
          label="Price"
          name="price"
          type="number"
          InputProps={{
            startAdornment: <InputAdornment position="start">$</InputAdornment>,
          }}
          value={formik.values.price}
          onChange={formik.handleChange}
          error={formik.touched.price && Boolean(formik.errors.price)}
          helperText={formik.touched.price && formik.errors.price}
        />

        <TextField
          required
          label="Amount"
          name="amount"
          type="number"
          value={formik.values.amount}
          onChange={formik.handleChange}
          error={formik.touched.amount && Boolean(formik.errors.amount)}
          helperText={formik.touched.amount && formik.errors.amount}
        />
      </Stack>

      <TextField
        label="Description"
        name="description"
        multiline
        rows={4}
        value={formik.values.description}
        onChange={formik.handleChange}
        error={formik.touched.description && Boolean(formik.errors.description)}
        helperText={formik.touched.description && formik.errors.description}
      />

      <TextField
        label="Publisher"
        name="publisher"
        value={formik.values.publisher}
        onChange={formik.handleChange}
        error={formik.touched.publisher && Boolean(formik.errors.publisher)}
        helperText={formik.touched.publisher && formik.errors.publisher}
      />
    </Stack>
  );
};
