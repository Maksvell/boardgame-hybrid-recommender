import {
  Box,
  Typography,
  Pagination as MuiPagination,
  FormControl,
  InputLabel,
  MenuItem,
  Select,
  SelectChangeEvent,
} from "@mui/material";
import { productPagination } from "./productListStyles";

interface PaginationProps {
  currentPage: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  onPageChange: (event: React.ChangeEvent<unknown>, page: number) => void;
  onPageSizeChange: (event: SelectChangeEvent<number>) => void;
}

export const ProductPagination: React.FC<PaginationProps> = ({
  currentPage,
  pageSize,
  totalCount,
  totalPages,
  onPageChange,
  onPageSizeChange,
}) => {
  const pageSizeOptions = [5, 10, 15, 20, 25];

  return (
    <Box sx={productPagination.container}>
      <Box sx={productPagination.controls}>
        <Typography variant="body2" color="text.secondary">
          Showing {(currentPage - 1) * pageSize + 1} -{" "}
          {Math.min(currentPage * pageSize, totalCount)} of {totalCount}{" "}
          products
        </Typography>
        <FormControl size="small" sx={productPagination.pageSize}>
          <InputLabel id="page-size-select-label">Items per page</InputLabel>
          <Select
            labelId="page-size-select-label"
            id="page-size-select"
            value={pageSize}
            label="Items per page"
            onChange={onPageSizeChange}
          >
            {pageSizeOptions.map((size) => (
              <MenuItem key={size} value={size}>
                {size}
              </MenuItem>
            ))}
          </Select>
        </FormControl>
      </Box>
      <MuiPagination
        count={totalPages}
        page={currentPage}
        onChange={onPageChange}
        color="primary"
        siblingCount={1}
        boundaryCount={1}
      />
    </Box>
  );
};
