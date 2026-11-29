import React from "react";
import { TextField, Box } from "@mui/material";
import SearchIcon from "@mui/icons-material/Search";
import { userSearchBar } from "../userStyles";

interface UserSearchBarProps {
  search: string;
  onSearchChange: (value: string) => void;
  onSearchSubmit: () => void;
}

export const UserSearchBar: React.FC<UserSearchBarProps> = ({
  search,
  onSearchChange,
  onSearchSubmit,
}) => {
  const handleChange = (event: React.ChangeEvent<HTMLInputElement>) => {
    onSearchChange(event.target.value);
  };

  const handleSubmit = (event: React.FormEvent) => {
    event.preventDefault();
    onSearchSubmit();
  };

  return (
    <Box component="div" onSubmit={handleSubmit}>
      <TextField
        fullWidth
        placeholder="Search users..."
        value={search}
        onChange={handleChange}
        onKeyDown={(e) => {
          if (e.key === 'Enter') {
            onSearchSubmit();
          }
        }}
        sx={userSearchBar.searchField}
        slotProps={{
          inputLabel: {
            shrink: true
          },
          input: {
            startAdornment: <SearchIcon sx={userSearchBar.searchIcon} />
          }
        }}
      />
    </Box>
  );
};