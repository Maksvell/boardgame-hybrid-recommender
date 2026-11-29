import { createSlice, createAsyncThunk } from "@reduxjs/toolkit";
import { authService } from "../services/authService";
import { LoginData } from "../models/Account/LoginData";
import { UserInfo } from "../models/Account/UserInfo";
import { UpdatedUser } from "../models/Account/UpdatedUser";
import { RegisterData } from "../models/Account/RegisterData";

interface AuthState {
  user: UserInfo | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  error: string | null;
  updateProfileLoading: boolean;
  updateProfileError: string | null;
  deleteAccountLoading: boolean;
  deleteAccountError: string | null;
  photoUploadLoading: boolean;
  photoUploadError: string | null;
}

const initialState: AuthState = {
  user: null,
  isAuthenticated: false,
  isLoading: false,
  error: null,
  updateProfileLoading: false,
  updateProfileError: null,
  deleteAccountLoading: false,
  deleteAccountError: null,
  photoUploadLoading: false,
  photoUploadError: null,
};

export const registerUser = createAsyncThunk(
  "auth/registerUser",
  async (registerData: RegisterData, { rejectWithValue }) => {
    try {
      await authService.register(registerData);

      await authService.login({
        userName: registerData.userName,
        password: registerData.password,
      });

      const userData = await authService.getCurrentUser();
      return userData;
    } catch (error: any) {
      console.error("Registration error:", error);
      return rejectWithValue(error.response?.data || "Registration failed");
    }
  }
);

export const loginUser = createAsyncThunk(
  "auth/loginUser",
  async (credentials: LoginData, { rejectWithValue }) => {
    try {
      await authService.login(credentials);

      const userData = await authService.getCurrentUser();

      return userData;
    } catch (error: any) {
      return rejectWithValue(error.response?.data || "Login failed");
    }
  }
);

export const updateUserProfile = createAsyncThunk(
  "auth/updateUserProfile",
  async (updatedData: UpdatedUser, { rejectWithValue }) => {
    try {
      await authService.updateAccount(updatedData);

      const updatedUserData = await authService.getCurrentUser();

      return updatedUserData;
    } catch (error: any) {
      console.error("Update profile error:", error);
      return rejectWithValue(error.response?.data || "Update profile failed");
    }
  }
);

export const logoutUser = createAsyncThunk(
  "auth/logoutUser",
  async (_, { rejectWithValue }) => {
    try {
      const response = await authService.logout();
      return response;
    } catch (error: any) {
      console.error("Logout error:", error);
      return rejectWithValue(error.response?.data || "Logout failed");
    }
  }
);

export const deleteUserAccount = createAsyncThunk(
  "auth/deleteUserAccount",
  async (_, { rejectWithValue }) => {
    try {
      const response = await authService.deleteAccount();
      return response;
    } catch (error: any) {
      console.error("Delete account error:", error);
      return rejectWithValue(error.response?.data || "Delete account failed");
    }
  }
);

export const addUserPhoto = createAsyncThunk(
  "auth/addUserPhoto",
  async (file: File, { rejectWithValue }) => {
    try {
      await authService.addPhoto(file);
      const userData = await authService.getCurrentUser();
      return userData;
    } catch (error: any) {
      console.error("Photo upload error:", error);
      return rejectWithValue(error.response?.data || "Photo upload failed");
    }
  }
);

export const setMainPhoto = createAsyncThunk(
  "auth/setMainPhoto",
  async (photoId: number, { rejectWithValue }) => {
    try {
      await authService.setMainPhoto(photoId);
      const userData = await authService.getCurrentUser();
      return userData;
    } catch (error: any) {
      console.error("Set main photo error:", error);
      return rejectWithValue(error.response?.data || "Set main photo failed");
    }
  }
);

export const deletePhoto = createAsyncThunk(
  "auth/deletePhoto",
  async (photoId: number, { rejectWithValue }) => {
    try {
      await authService.deletePhoto(photoId);
      const userData = await authService.getCurrentUser();
      return userData;
    } catch (error: any) {
      console.error("Delete photo error:", error);
      return rejectWithValue(error.response?.data || "Delete photo failed");
    }
  }
);

export const authSlice = createSlice({
  name: "auth",
  initialState,
  reducers: {},
  extraReducers: (builder) => {
    builder
      .addCase(loginUser.pending, (state) => {
        state.isLoading = true;
        state.error = null;
      })
      .addCase(loginUser.fulfilled, (state, action) => {
        state.isLoading = false;
        state.isAuthenticated = true;
        state.user = action.payload;
      })
      .addCase(loginUser.rejected, (state, action) => {
        state.isLoading = false;
        state.isAuthenticated = false;
        state.error = action.payload as string;
      })
      .addCase(logoutUser.pending, (state) => {
        state.isLoading = true;
        state.error = null;
      })
      .addCase(logoutUser.fulfilled, (state) => {
        state.isAuthenticated = false;
        state.user = null;
        state.isLoading = false;
      })
      .addCase(logoutUser.rejected, (state, action) => {
        state.isLoading = false;
        state.error = action.payload as string;
        state.isAuthenticated = false;
        state.user = null;
      })
      .addCase(updateUserProfile.pending, (state) => {
        state.updateProfileLoading = true;
        state.updateProfileError = null;
      })
      .addCase(updateUserProfile.fulfilled, (state, action) => {
        state.updateProfileLoading = false;
        state.user = action.payload;
        state.updateProfileError = null;
      })
      .addCase(updateUserProfile.rejected, (state, action) => {
        state.updateProfileLoading = false;
        state.updateProfileError = action.payload as string;
      })
      .addCase(registerUser.pending, (state) => {
        state.isLoading = true;
        state.error = null;
      })
      .addCase(registerUser.fulfilled, (state, action) => {
        state.isLoading = false;
        state.isAuthenticated = true;
        state.user = action.payload;
      })
      .addCase(registerUser.rejected, (state, action) => {
        state.isLoading = false;
        state.isAuthenticated = false;
        state.error = action.payload as string;
      })
      .addCase(deleteUserAccount.pending, (state) => {
        state.deleteAccountLoading = true;
        state.deleteAccountError = null;
      })
      .addCase(deleteUserAccount.fulfilled, (state) => {
        state.isAuthenticated = false;
        state.user = null;
        state.deleteAccountLoading = false;
        state.deleteAccountError = null;
      })
      .addCase(deleteUserAccount.rejected, (state, action) => {
        state.deleteAccountLoading = false;
        state.deleteAccountError = action.payload as string;
      })
      .addCase(addUserPhoto.pending, (state) => {
        state.photoUploadLoading = true;
        state.photoUploadError = null;
      })
      .addCase(addUserPhoto.fulfilled, (state, action) => {
        state.photoUploadLoading = false;
        state.user = action.payload;
        state.photoUploadError = null;
      })
      .addCase(addUserPhoto.rejected, (state, action) => {
        state.photoUploadLoading = false;
        state.photoUploadError = action.payload as string;
      })
      .addCase(setMainPhoto.fulfilled, (state, action) => {
        state.user = action.payload;
      })
      .addCase(deletePhoto.fulfilled, (state, action) => {
        state.user = action.payload;
      });
  },
});

export default authSlice.reducer;
