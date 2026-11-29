import {
  Box,
  Typography,
  TextField,
  Select,
  MenuItem,
  Button,
  Chip,
} from "@mui/material";
import { FilterList as FilterIcon, Add } from "@mui/icons-material";
import { SelectChangeEvent } from "@mui/material";
import { UserInfo } from "../../../models/Account/UserInfo";
import { isModerator } from "../../../utils/isModerator";
import { productListHeader } from "./productListStyles";

interface ProductListHeaderProps {
  searchVal: string;
  orderBy: string;
  user: UserInfo | null;
  activeFiltersCount: number;
  onSearchChange: (event: React.ChangeEvent<HTMLInputElement>) => void;
  onOrderByChange: (event: SelectChangeEvent) => void;
  onFilterClick: () => void;
  onAddClick: () => void;
}

export const ProductListHeader: React.FC<ProductListHeaderProps> = ({
  searchVal,
  orderBy,
  user,
  activeFiltersCount,
  onSearchChange,
  onOrderByChange,
  onFilterClick,
  onAddClick,
}) => {
  const orderByOptions = [
    { value: "name", label: "Name: A to Z" },
    { value: "higher-price", label: "Price: High to Low" },
    { value: "lower-price", label: "Price: Low to High" },
    { value: "rating", label: "Top Rated" },
  ];

  return (
    <Box sx={productListHeader.container}>
      <Typography variant="h4" sx={productListHeader.title}>
        Our Products
      </Typography>
      <Box sx={productListHeader.controlsBox}>
        {isModerator(user) && (
          <Button
            variant="outlined"
            startIcon={<Add />}
            onClick={onAddClick}
            sx={productListHeader.addButton}
          >
            Add
          </Button>
        )}

        <TextField
          variant="outlined"
          placeholder="Search products..."
          value={searchVal}
          onChange={onSearchChange}
          sx={productListHeader.searchField}
        />
        <Select
          value={orderBy}
          onChange={onOrderByChange}
          sx={productListHeader.orderSelect}
        >
          {orderByOptions.map((option) => (
            <MenuItem key={option.value} value={option.value}>
              {option.label}
            </MenuItem>
          ))}
        </Select>
        <Button
          variant="outlined"
          startIcon={<FilterIcon />}
          onClick={onFilterClick}
          sx={productListHeader.filterButton}
        >
          Filters
          {activeFiltersCount > 0 && (
            <Chip
              size="small"
              label={activeFiltersCount}
              color="primary"
              sx={{ ml: 1 }}
            />
          )}
        </Button>
      </Box>
    </Box>
  );
};
