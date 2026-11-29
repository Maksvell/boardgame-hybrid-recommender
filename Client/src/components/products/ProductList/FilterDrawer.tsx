import {
  Drawer,
  Box,
  Typography,
  IconButton,
  Stack,
  Button,
} from "@mui/material";
import { Close as CloseIcon } from "@mui/icons-material";
import { RangeFilter } from "./RangeFilter";
import { CheckboxFilter } from "./CheckboxFilter";
import { filterDrawer } from "./productListStyles";

interface FilterDrawerProps {
  open: boolean;
  onClose: () => void;
  filters: {
    priceRange: number[];
    ageRange: number[];
    playerCountRange: number[];
    selectedTypes: string[];
    selectedThemes: string[];
    selectedGenres: string[];
    selectedCategories: string[];
  };
  options: {
    types: string[];
    themes: string[];
    genres: string[];
    categories: string[];
  };
  onFilterChange: {
    onPriceRangeChange: (event: Event, newValue: number | number[]) => void;
    onAgeRangeChange: (event: Event, newValue: number | number[]) => void;
    onPlayerCountRangeChange: (
      event: Event,
      newValue: number | number[]
    ) => void;
    onTypeChange: (type: string) => void;
    onThemeChange: (theme: string) => void;
    onGenreChange: (genre: string) => void;
    onCategoryChange: (category: string) => void;
  };
  onApplyFilters: () => void;
  onResetFilters: () => void;
  isLoading: boolean;
}

export const FilterDrawer: React.FC<FilterDrawerProps> = ({
  open,
  onClose,
  filters,
  options,
  onFilterChange,
  onApplyFilters,
  onResetFilters,
}) => {
  return (
    <Drawer
      anchor="right"
      open={open}
      onClose={onClose}
      sx={{ "& .MuiDrawer-paper": filterDrawer.paper }}
    >
      <Box sx={filterDrawer.header}>
        <Typography variant="h6">Filters</Typography>
        <IconButton onClick={onClose}>
          <CloseIcon />
        </IconButton>
      </Box>

      <Stack spacing={3}>
        <RangeFilter
          label="Price Range"
          value={filters.priceRange}
          onChange={onFilterChange.onPriceRangeChange}
          min={0}
          max={1000}
          formatLabel={(value) => `$${value}`}
        />

        <RangeFilter
          label="Age Range"
          value={filters.ageRange}
          onChange={onFilterChange.onAgeRangeChange}
          min={0}
          max={18}
          formatLabel={(value) => `${value}+ years`}
        />

        <RangeFilter
          label="Number of Players"
          value={filters.playerCountRange}
          onChange={onFilterChange.onPlayerCountRangeChange}
          min={1}
          max={8}
          formatLabel={(value) => `${value} player${value !== 1 ? "s" : ""}`}
        />

        <CheckboxFilter
          label="Types"
          options={options.types}
          selectedOptions={filters.selectedTypes}
          onChange={onFilterChange.onTypeChange}
        />

        <CheckboxFilter
          label="Themes"
          options={options.themes}
          selectedOptions={filters.selectedThemes}
          onChange={onFilterChange.onThemeChange}
        />

        <CheckboxFilter
          label="Genres"
          options={options.genres}
          selectedOptions={filters.selectedGenres}
          onChange={onFilterChange.onGenreChange}
        />

        <CheckboxFilter
          label="Categories"
          options={options.categories}
          selectedOptions={filters.selectedCategories}
          onChange={onFilterChange.onCategoryChange}
        />

        <Box sx={filterDrawer.buttonsContainer}>
          <Button
            variant="contained"
            color="primary"
            fullWidth
            onClick={onApplyFilters}
          >
            Apply Filters
          </Button>
          <Button
            variant="outlined"
            color="primary"
            fullWidth
            onClick={onResetFilters}
          >
            Reset
          </Button>
        </Box>
      </Stack>
    </Drawer>
  );
};
