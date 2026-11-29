import { UserInfo } from "../models/Account/UserInfo";
import { RolesEnum } from "../models/Enums/RolesEnum";

export const isModerator = (user: UserInfo | null): boolean => {
  if (!user) return false;
  return (
    user.roles.includes(RolesEnum.Moderator) ||
    user.roles.includes(RolesEnum.Admin)
  );
};

export const isAdmin = (user: UserInfo | null): boolean => {
  if (!user) return false;
  return user.roles.includes(RolesEnum.Admin);
};

export const isWorker = (user: UserInfo | null): boolean => {
  if (!user) return false;
  return (
    user.roles.includes(RolesEnum.Worker) ||
    user.roles.includes(RolesEnum.Admin)
  );
};
