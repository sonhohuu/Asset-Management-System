import axios from "axios";

export const apiClient = axios.create({
  baseURL: "https://localhost:7000/api/v1",
  headers: {
    "Content-Type": "application/json",
  },
});
