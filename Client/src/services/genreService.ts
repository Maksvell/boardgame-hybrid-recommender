import { GetGenre } from "../models/Product/GameInfo/Genre/GetGenre";
import { SetGenre } from "../models/Product/GameInfo/Genre/SetGenre";
import { createGenericService } from "./genericTypeServiceFactory";

const genreServiceBase = createGenericService<GetGenre, SetGenre>("genre");

export const genreService = {
  getGenres: genreServiceBase.getItems,
  getGenreById: genreServiceBase.getItemById,
  addGenre: (data: SetGenre): Promise<void> => genreServiceBase.addItem(data),
  updateGenre: (id: number, data: SetGenre): Promise<void> =>
    genreServiceBase.updateItem(id, data),
  deleteGenre: (id: number): Promise<void> => genreServiceBase.deleteItem(id),
};
