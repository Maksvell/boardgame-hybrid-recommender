import { GetCategory } from "../models/Product/GameInfo/Category/GetCategory";
import { SetCategory } from "../models/Product/GameInfo/Category/SetCategory";
import { createGenericService } from "./genericTypeServiceFactory";

const categoryServiceBase = createGenericService<GetCategory, SetCategory>(
  "category"
);

export const categoryService = {
  getCategories: categoryServiceBase.getItems,
  getCategoryById: categoryServiceBase.getItemById,
  addCategory: (data: SetCategory): Promise<void> =>
    categoryServiceBase.addItem(data),
  updateCategory: (id: number, data: SetCategory): Promise<void> =>
    categoryServiceBase.updateItem(id, data),
  deleteCategory: (id: number): Promise<void> =>
    categoryServiceBase.deleteItem(id),
};
