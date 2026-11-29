import { GetTheme } from "../models/Product/Theme/GetTheme";
import { SetTheme } from "../models/Product/Theme/SetTheme";
import { createGenericService } from "./genericTypeServiceFactory";

const themeServiceBase = createGenericService<GetTheme, SetTheme>("theme");

export const themeService = {
  getThemes: themeServiceBase.getItems,
  getThemeById: themeServiceBase.getItemById,
  addTheme: (data: SetTheme): Promise<void> => themeServiceBase.addItem(data),
  updateTheme: (id: number, data: SetTheme): Promise<void> =>
    themeServiceBase.updateItem(id, data),
  deleteTheme: (id: number): Promise<void> => themeServiceBase.deleteItem(id),
};
