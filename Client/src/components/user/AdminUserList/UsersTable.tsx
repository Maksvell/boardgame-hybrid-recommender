import React from "react";
import {
  TableContainer,
  Table,
  TableHead,
  TableBody,
  TableRow,
  TableCell,
  Paper,
  Box,
  Avatar,
  Chip,
  IconButton,
  Tooltip,
  Typography,
} from "@mui/material";
import EditIcon from "@mui/icons-material/Edit";
import DeleteIcon from "@mui/icons-material/Delete";
import { UserWithRoles } from "../../../models/Account/UserWithRoles";
import { RolesEnum } from "../../../models/Enums/RolesEnum";
import { useRoleHelpers } from "../../../hooks/useRoleHelper";
import { usersTable } from "../userStyles";

interface UsersTableProps {
  users: UserWithRoles[];
  onEditRole: (user: UserWithRoles) => void;
  onDeleteUser: (user: UserWithRoles) => void;
  // ролі змінює лише адміністратор, модератор може тільки видаляти облікові записи
  canEditRoles: boolean;
}

export const UsersTable: React.FC<UsersTableProps> = ({
  users,
  onEditRole,
  onDeleteUser,
  canEditRoles,
}) => {
  const { getRoleName, getRoleColor } = useRoleHelpers();

  return (
    <>
      <TableContainer component={Paper}>
        <Table sx={usersTable.table} aria-label="user management table">
          <TableHead>
            <TableRow>
              <TableCell>Avatar</TableCell>
              <TableCell>Username</TableCell>
              <TableCell>Email</TableCell>
              <TableCell>Roles</TableCell>
              <TableCell align="center">Actions</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {users.map((user) => (
              <TableRow key={user.id} sx={usersTable.tableRow}>
                <TableCell>
                  <Avatar src={user.mainPhoto?.url} sx={usersTable.avatar}>
                    {user.userName?.[0].toUpperCase()}
                  </Avatar>
                </TableCell>
                <TableCell>{user.userName}</TableCell>
                <TableCell>{user.email}</TableCell>
                <TableCell>
                  <Box sx={usersTable.rolesBox}>
                    {user.roles.map((role) => (
                      <Chip
                        key={role}
                        label={getRoleName(role)}
                        color={getRoleColor(role)}
                        size="small"
                      />
                    ))}
                  </Box>
                </TableCell>
                <TableCell align="center">
                  <Box sx={usersTable.actionsBox}>
                    {canEditRoles && (
                      <Tooltip title="Edit Roles">
                        <IconButton
                          onClick={() => onEditRole(user)}
                          color="primary"
                        >
                          <EditIcon />
                        </IconButton>
                      </Tooltip>
                    )}
                    <Tooltip title="Delete User">
                      <IconButton
                        onClick={() => onDeleteUser(user)}
                        color="error"
                        disabled={user.roles.includes(RolesEnum.Admin)}
                      >
                        <DeleteIcon />
                      </IconButton>
                    </Tooltip>
                  </Box>
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </TableContainer>

      {users.length === 0 && (
        <Box sx={usersTable.noUsersBox}>
          <Typography variant="body1" color="textSecondary">
            No users found.
          </Typography>
        </Box>
      )}
    </>
  );
};
