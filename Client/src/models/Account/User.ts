import { AccountPhoto } from "./AccountPhoto";

export interface User {
  id: number;
  userName: string;
  email: string;
  mainPhoto: AccountPhoto;
}
