import {
  FormControl,
  FormLabel,
  FormGroup,
  FormControlLabel,
  Checkbox,
} from "@mui/material";

interface CheckboxFilterProps {
  label: string;
  options: string[];
  selectedOptions: string[];
  onChange: (option: string) => void;
}

export const CheckboxFilter: React.FC<CheckboxFilterProps> = ({
  label,
  options,
  selectedOptions,
  onChange,
}) => {
  return (
    <FormControl>
      <FormLabel>{label}</FormLabel>
      <FormGroup>
        {options.map((option) => (
          <FormControlLabel
            key={option}
            control={
              <Checkbox
                checked={selectedOptions.includes(option)}
                onChange={() => onChange(option)}
              />
            }
            label={option}
          />
        ))}
      </FormGroup>
    </FormControl>
  );
};
