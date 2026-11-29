import { LoginData } from "../models/Account/LoginData";
import { RegisterData } from "../models/Account/RegisterData";
import { UpdatedUser } from "../models/Account/UpdatedUser";
import { RolesEnum } from "../models/Enums/RolesEnum";
import { apiClient } from "./apiClient";

export const authService = {
  register: async (registerData: RegisterData) => {
    const response = await apiClient.post("/account/register", registerData);
    return response.data;
  },
  login: async (credentials: LoginData) => {
    const response = await apiClient.post("/account/login", credentials);
    return response.data;
  },
  logout: async () => {
    const response = await apiClient.post("/account/logout");
    return response.data;
  },
  getCurrentUser: async () => {
    const response = await apiClient.get("/account");
    const userData = response.data;

    return {
      ...userData,
      roles: userData.roles.map((role: number) => role as RolesEnum),
    };
  },
  updateAccount: async (updatedData: UpdatedUser) => {
    const response = await apiClient.put("/account", updatedData);
    return response.data;
  },
  deleteAccount: async () => {
    const response = await apiClient.delete("/account");
    return response.data;
  },
  addPhoto: async (file: File) => {
    const formData = new FormData();
    formData.append("file", file);
    const response = await apiClient.post("/account/photo", formData, {
      headers: {
        "Content-Type": "multipart/form-data",
      },
    });
    return response.data;
  },
  setMainPhoto: async (photoId: number) => {
    const response = await apiClient.put(`/account/set-main-photo/${photoId}`);
    return response.data;
  },
  deletePhoto: async (photoId: number) => {
    const response = await apiClient.delete(`/account/photo/${photoId}`);
    return response.data;
  },
};
