import React from "react";
import { Box, Container } from "@mui/material";
import { GenericTypeManager } from "./GenericTypeManager";
import { GetCategory } from "../../../models/Product/GameInfo/Category/GetCategory";
import { GetGenre } from "../../../models/Product/GameInfo/Genre/GetGenre";
import { GetTheme } from "../../../models/Product/Theme/GetTheme";
import { categoryService } from "../../../services/categoryService";
import { genreService } from "../../../services/genreService";
import { themeService } from "../../../services/themeService";
import { typesPage } from "./typesManagerStyles";

export const TypesPage: React.FC = () => {
  return (
    <Container maxWidth="xl" sx={typesPage.container}>
      <Box sx={typesPage.contentBox}>
        <Box sx={typesPage.columnBox}>
          <GenericTypeManager<GetTheme>
            title="Themes"
            getItems={themeService.getThemes}
            addItem={(item: { name: string }) =>
              themeService.addTheme({ name: item.name })
            }
            updateItem={(id, item) =>
              themeService.updateTheme(id as number, { name: item.name })
            }
            deleteItem={(id) => themeService.deleteTheme(id as number)}
          />
        </Box>

        <Box sx={typesPage.columnBox}>
          <GenericTypeManager<GetGenre>
            title="Genres"
            getItems={genreService.getGenres}
            addItem={(item: { name: string }) =>
              genreService.addGenre({ name: item.name })
            }
            updateItem={(id, item) =>
              genreService.updateGenre(id as number, { name: item.name })
            }
            deleteItem={(id) => genreService.deleteGenre(id as number)}
          />
        </Box>

        <Box sx={typesPage.columnBox}>
          <GenericTypeManager<GetCategory>
            title="Categories"
            getItems={categoryService.getCategories}
            addItem={(item: { name: string }) =>
              categoryService.addCategory({ name: item.name })
            }
            updateItem={(id, item) =>
              categoryService.updateCategory(id as number, { name: item.name })
            }
            deleteItem={(id) => categoryService.deleteCategory(id as number)}
          />
        </Box>
      </Box>
    </Container>
  );
};
