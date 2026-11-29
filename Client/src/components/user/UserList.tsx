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
import { User } from "../../models/Account/User";
import { PaginationHeaders } from "../../models/Common/PaginationHeader";
import { userService } from "../../services/userService";
import { UserCard } from "./UserCard";
import { UserSearchBar } from "./AdminUserList/UserSearchBar";
import { userListPage } from "./userStyles";

export const UserListPage: React.FC = () => {
  const [users, setUsers] = useState<User[]>([]);
  const [loading, setLoading] = useState(true);
  const [pagination, setPagination] = useState<PaginationHeaders>({
    currentPage: 1,
    itemsPerPage: 10,
    totalItems: 0,
    totalPages: 0,
  });
  const [search, setSearch] = useState("");
  const [pageSize, setPageSize] = useState("10");

  const loadUsers = async (page = 1) => {
    setLoading(true);
    try {
      const response = await userService.getUsers({
        pageNumber: page,
        pageSize: Number(pageSize),
        search: search,
      });
      setUsers(response.users);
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

  return (
    <Container maxWidth="lg" sx={userListPage.container}>
      <Box sx={userListPage.headerBox}>
        <Typography variant="h4" component="h1" gutterBottom>
          Users
        </Typography>
        <UserSearchBar
          search={search}
          onSearchChange={handleSearchChange}
          onSearchSubmit={handleSearchSubmit}
        />
      </Box>

      {loading ? (
        <Box sx={userListPage.loadingBox}>
          <CircularProgress />
        </Box>
      ) : (
        <>
          <Box sx={userListPage.gridBox}>
            {users.map((user) => (
              <UserCard key={user.id} user={user} />
            ))}
          </Box>

          {users.length === 0 && (
            <Box sx={userListPage.emptyBox}>
              <Typography variant="body1" color="textSecondary">
                No users found.
              </Typography>
            </Box>
          )}

          {pagination.totalPages > 0 && (
            <Box sx={userListPage.paginationBox}>
              <Pagination
                count={pagination.totalPages}
                page={pagination.currentPage}
                onChange={handlePageChange}
                color="primary"
              />
              <Box sx={userListPage.pageSizeBox}>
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
    </Container>
  );
};
