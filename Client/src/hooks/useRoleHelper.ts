import { RolesEnum } from "../models/Enums/RolesEnum";

type RoleColor =
  | "default"
  | "primary"
  | "secondary"
  | "error"
  | "info"
  | "success"
  | "warning";

export const useRoleHelpers = () => {
  const getRoleName = (role: RolesEnum): string => {
    switch (role) {
      case RolesEnum.User:
        return "User";
      case RolesEnum.Worker:
        return "Worker";
      case RolesEnum.Moderator:
        return "Moderator";
      case RolesEnum.Admin:
        return "Admin";
      default:
        return "Unknown";
    }
  };

  const getRoleColor = (role: RolesEnum): RoleColor => {
    switch (role) {
      case RolesEnum.User:
        return "default";
      case RolesEnum.Worker:
        return "info";
      case RolesEnum.Moderator:
        return "warning";
      case RolesEnum.Admin:
        return "error";
      default:
        return "default";
    }
  };

  return {
    getRoleName,
    getRoleColor,
  };
};
