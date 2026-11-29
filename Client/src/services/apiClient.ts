import axios from "axios";

// запити йдуть через проксі vite (vite.config.ts), тож клієнт і API мають одне походження
// і cookie з SameSite=Strict надсилаються
const BASE_URL = "/api";

export const apiClient = axios.create({
  baseURL: BASE_URL,
  headers: {
    "Content-Type": "application/json",
    Accept: "application/json",
  },
  withCredentials: true,
});

apiClient.interceptors.request.use(
  (config) => {
    return config;
  },
  (error) => {
    return Promise.reject(error);
  }
);

apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response) {
      console.error(
        "API Error:",
        `Status: ${error.response.status},`,
        `Message: ${error.response.data || error.message}`
      );
    } else if (error.request) {
      console.error("API Error: No response received", error.request);
    } else {
      console.error("API Error: Request setup issue", error.message);
    }
    return Promise.reject(error);
  }
);
