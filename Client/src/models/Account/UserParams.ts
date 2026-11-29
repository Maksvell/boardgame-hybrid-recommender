import { PaginationParams } from "../Common/PaginationParams";

export interface UserParams extends PaginationParams {
  search?: string;
}
