import { UserInfo } from "../models/Account/UserInfo";
import { apiClient } from "./apiClient";
import { PaginationHeaders } from "../models/Common/PaginationHeader";
import { UserParams } from "../models/Account/UserParams";
import { RolesEnum } from "../models/Enums/RolesEnum";
import { UserWithRoles } from "../models/Account/UserWithRoles";

export const userService = {
  async getUser(id: number): Promise<UserInfo> {
    const response = await apiClient.get(`/user/${id}`);
    return response.data;
  },

  async getUsers(params: UserParams) {
    const response = await apiClient.get(`/user`, { params });

    const paginationHeaders = response.headers["pagination"];
    const pagination: PaginationHeaders = paginationHeaders
      ? JSON.parse(paginationHeaders)
      : {
          currentPage: 1,
          itemsPerPage: 10,
          totalItems: 0,
          totalPages: 0,
        };

    return {
      users: response.data,
      pagination,
    };
  },

  async getUsersWithRoles(params: UserParams) {
    const response = await apiClient.get(`/user/roles`, { params });
    const usersData = response.data;

    const paginationHeaders = response.headers["pagination"];
    const pagination: PaginationHeaders = paginationHeaders
      ? JSON.parse(paginationHeaders)
      : {
          currentPage: 1,
          itemsPerPage: 10,
          totalItems: 0,
          totalPages: 0,
        };

    const users = usersData.map((user: UserWithRoles) => ({
      ...user,
      roles: user.roles.map((role: number) => role as RolesEnum),
    }));

    return {
      users,
      pagination,
    };
  },

  async updateUserRole(id: number, role: RolesEnum): Promise<void> {
    await apiClient.put(`/user/${id}`, { role });
  },

  async deleteUser(id: number): Promise<void> {
    await apiClient.delete(`user/${id}`);
  },
};
