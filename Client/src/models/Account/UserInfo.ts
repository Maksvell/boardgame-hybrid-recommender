import { RolesEnum } from "../Enums/RolesEnum";
import { AccountPhoto } from "./AccountPhoto";

export interface UserInfo {
  id: number;
  userName: string;
  email: string;
  fullname?: string;
  description?: string;
  interests?: string;
  photos: AccountPhoto[];
  roles: RolesEnum[];
}
