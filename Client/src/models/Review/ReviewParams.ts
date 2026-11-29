import { PaginationParams } from "../Common/PaginationParams";

export interface ReviewParams extends PaginationParams {
  withText: boolean;
  orderBy?: string;
}
