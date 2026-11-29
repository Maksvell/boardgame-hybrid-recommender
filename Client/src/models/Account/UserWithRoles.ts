import { RolesEnum } from "../Enums/RolesEnum";
import { AccountPhoto } from "./AccountPhoto";

export interface UserWithRoles {
  id: number;
  userName: string;
  email: string;
  mainPhoto: AccountPhoto;
  roles: RolesEnum[];
}
