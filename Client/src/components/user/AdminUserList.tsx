import React, { useEffect, useState } from "react";
import {
  Container,
  Typography,
  Box,
  Pagination,
  CircularProgress,
  FormControl,
  InputLabel,
  MenuItem,
  Select,
  SelectChangeEvent,
} from "@mui/material";
import { PaginationHeaders } from "../../models/Common/PaginationHeader";
import { userService } from "../../services/userService";
import { UserWithRoles } from "../../models/Account/UserWithRoles";
import { RolesEnum } from "../../models/Enums/RolesEnum";
import { UserSearchBar } from "./AdminUserList/UserSearchBar";
import { UsersTable } from "./AdminUserList/UsersTable";
import { DeleteUserDialog } from "./AdminUserList/DeleteUserDialog";
import { RoleEditDialog } from "./AdminUserList/RoleEditDialog";
import { RecommenderPanel } from "./AdminUserList/RecommenderPanel";
import { adminUserListPage } from "./userStyles";
import { useSelector } from "react-redux";
import { RootState } from "../../store/store";
import { isAdmin } from "../../utils/isModerator";

export const AdminUserListPage: React.FC = () => {
  const { user: currentUser } = useSelector((state: RootState) => state.auth);
  const admin = isAdmin(currentUser);
  const [users, setUsers] = useState<UserWithRoles[]>([]);
  const [loading, setLoading] = useState(true);
  const [pagination, setPagination] = useState<PaginationHeaders>({
    currentPage: 1,
    itemsPerPage: 10,
    totalItems: 0,
    totalPages: 0,
  });
  const [search, setSearch] = useState("");
  const [pageSize, setPageSize] = useState("10");

  const [editDialogOpen, setEditDialogOpen] = useState(false);
  const [selectedUser, setSelectedUser] = useState<UserWithRoles | null>(null);
  const [selectedRole, setSelectedRole] = useState<RolesEnum | "">("");

  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [userToDelete, setUserToDelete] = useState<UserWithRoles | null>(null);

  const loadUsers = async (page = 1) => {
    setLoading(true);
    try {
      const response = await userService.getUsersWithRoles({
        pageNumber: page,
        pageSize: Number(pageSize),
        search: search,
      });
      setUsers(response.users ?? []);
      setPagination(response.pagination);
    } catch (error) {
      console.error("Failed to load users:", error);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadUsers();
  }, [pageSize]);

  const handlePageChange = (
    _event: React.ChangeEvent<unknown>,
    page: number
  ) => {
    loadUsers(page);
  };

  const handleSearchChange = (value: string) => {
    setSearch(value);
  };

  const handleSearchSubmit = () => {
    loadUsers(1);
  };

  const handlePageSizeChange = (event: SelectChangeEvent) => {
    setPageSize(event.target.value);
  };

  const handleOpenEditDialog = (user: UserWithRoles) => {
    setSelectedUser(user);
    setSelectedRole("");
    setEditDialogOpen(true);
  };

  const handleCloseEditDialog = () => {
    setEditDialogOpen(false);
    setSelectedUser(null);
  };

  const handleRoleChange = (role: RolesEnum | "") => {
    setSelectedRole(role);
  };

  const handleUpdateRole = async () => {
    if (selectedUser && selectedRole) {
      try {
        await userService.updateUserRole(
          selectedUser.id,
          selectedRole as RolesEnum
        );
        loadUsers(pagination.currentPage);
        handleCloseEditDialog();
      } catch (error) {
        console.error("Failed to update user role:", error);
      }
    }
  };

  const handleOpenDeleteDialog = (user: UserWithRoles) => {
    setUserToDelete(user);
    setDeleteDialogOpen(true);
  };

  const handleCloseDeleteDialog = () => {
    setDeleteDialogOpen(false);
    setUserToDelete(null);
  };

  const handleDeleteUser = async () => {
    if (userToDelete) {
      try {
        await userService.deleteUser(userToDelete.id);
        loadUsers(pagination.currentPage);
        handleCloseDeleteDialog();
      } catch (error) {
        console.error("Failed to delete user:", error);
      }
    }
  };

  return (
    <Container maxWidth="lg" sx={adminUserListPage.container}>
      {admin && <RecommenderPanel />}

      <Box sx={adminUserListPage.headerBox}>
        <Typography variant="h4" component="h1" gutterBottom>
          {admin ? "Admin User Management" : "User Management"}
        </Typography>
        <UserSearchBar
          search={search}
          onSearchChange={handleSearchChange}
          onSearchSubmit={handleSearchSubmit}
        />
      </Box>

      {loading ? (
        <Box sx={adminUserListPage.loadingBox}>
          <CircularProgress />
        </Box>
      ) : (
        <>
          <UsersTable
            users={users}
            onEditRole={handleOpenEditDialog}
            canEditRoles={admin}
            onDeleteUser={handleOpenDeleteDialog}
          />

          {pagination.totalPages > 0 && (
            <Box sx={adminUserListPage.paginationBox}>
              <Pagination
                count={pagination.totalPages}
                page={pagination.currentPage}
                onChange={handlePageChange}
                color="primary"
              />
              <Box sx={adminUserListPage.pageSizeBox}>
                <FormControl fullWidth size="small">
                  <InputLabel id="page-size-select-label">
                    Items per page
                  </InputLabel>
                  <Select
                    labelId="page-size-select-label"
                    id="page-size-select"
                    value={pageSize}
                    label="Items per page"
                    onChange={handlePageSizeChange}
                  >
                    <MenuItem value="5">5</MenuItem>
                    <MenuItem value="10">10</MenuItem>
                    <MenuItem value="25">25</MenuItem>
                    <MenuItem value="50">50</MenuItem>
                  </Select>
                </FormControl>
              </Box>
            </Box>
          )}
        </>
      )}

      <RoleEditDialog
        open={editDialogOpen}
        user={selectedUser}
        selectedRole={selectedRole}
        onClose={handleCloseEditDialog}
        onRoleChange={handleRoleChange}
        onUpdateRole={handleUpdateRole}
      />

      <DeleteUserDialog
        open={deleteDialogOpen}
        user={userToDelete}
        onClose={handleCloseDeleteDialog}
        onDelete={handleDeleteUser}
      />
    </Container>
  );
};
