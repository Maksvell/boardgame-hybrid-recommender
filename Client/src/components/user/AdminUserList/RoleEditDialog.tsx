import React from "react";
import {
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  Button,
  Box,
  Typography,
  Chip,
  FormControl,
  InputLabel,
  Select,
  MenuItem,
  SelectChangeEvent,
} from "@mui/material";
import { UserWithRoles } from "../../../models/Account/UserWithRoles";
import { RolesEnum } from "../../../models/Enums/RolesEnum";
import { useRoleHelpers } from "../../../hooks/useRoleHelper";
import { roleEditDialog } from "../userStyles";

interface RoleEditDialogProps {
  open: boolean;
  user: UserWithRoles | null;
  selectedRole: RolesEnum | "";
  onClose: () => void;
  onRoleChange: (role: RolesEnum | "") => void;
  onUpdateRole: () => void;
}

export const RoleEditDialog: React.FC<RoleEditDialogProps> = ({
  open,
  user,
  selectedRole,
  onClose,
  onRoleChange,
  onUpdateRole,
}) => {
  const { getRoleName, getRoleColor } = useRoleHelpers();

  const handleChange = (event: SelectChangeEvent<RolesEnum | "">) => {
    onRoleChange(event.target.value as RolesEnum);
  };

  if (!user) return null;

  return (
    <Dialog open={open} onClose={onClose}>
      <DialogTitle>Manage Roles for {user.userName}</DialogTitle>
      <DialogContent>
        <Box sx={roleEditDialog.rolesContainer}>
          <Typography variant="subtitle2">Current Roles:</Typography>
          <Box sx={roleEditDialog.roleChipsBox}>
            {user.roles.map((role) => (
              <Chip
                key={role}
                label={getRoleName(role)}
                color={getRoleColor(role)}
              />
            ))}
          </Box>
        </Box>
        <FormControl fullWidth sx={roleEditDialog.formControl}>
          <InputLabel id="role-select-label">Add/Remove Role</InputLabel>
          <Select<RolesEnum | "">
            labelId="role-select-label"
            value={selectedRole}
            onChange={handleChange}
            label="Add/Remove Role"
          >
            <MenuItem value={RolesEnum.User}>User</MenuItem>
            <MenuItem value={RolesEnum.Worker}>Worker</MenuItem>
            <MenuItem value={RolesEnum.Moderator}>Moderator</MenuItem>
            <MenuItem value={RolesEnum.Admin}>Admin</MenuItem>
          </Select>
        </FormControl>
        <Typography
          variant="caption"
          color="textSecondary"
          sx={roleEditDialog.noteText}
        >
          Note: This will add the role if the user doesn't have it, or remove it
          if they already do.
        </Typography>
      </DialogContent>
      <DialogActions>
        <Button onClick={onClose}>Cancel</Button>
        <Button
          onClick={onUpdateRole}
          color="primary"
          variant="contained"
          disabled={!selectedRole}
        >
          Update Role
        </Button>
      </DialogActions>
    </Dialog>
  );
};
