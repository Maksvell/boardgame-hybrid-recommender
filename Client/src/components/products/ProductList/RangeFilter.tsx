import { FormControl, FormLabel, Slider, Box, Typography } from "@mui/material";
import { rangeFilter } from "./productListStyles";

interface RangeFilterProps {
  label: string;
  value: number[];
  onChange: (event: Event, newValue: number | number[]) => void;
  min: number;
  max: number;
  formatLabel: (value: number) => string;
}

export const RangeFilter: React.FC<RangeFilterProps> = ({
  label,
  value,
  onChange,
  min,
  max,
  formatLabel,
}) => {
  return (
    <FormControl sx={rangeFilter.formControl}>
      <FormLabel>{label}</FormLabel>
      <Slider
        value={value}
        onChange={onChange}
        valueLabelDisplay="auto"
        min={min}
        max={max}
        sx={rangeFilter.slider}
      />
      <Box sx={rangeFilter.labelsBox}>
        <Typography variant="body2">{formatLabel(value[0])}</Typography>
        <Typography variant="body2">{formatLabel(value[1])}</Typography>
      </Box>
    </FormControl>
  );
};
