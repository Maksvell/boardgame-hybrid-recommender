import { useState, useEffect } from "react";
import { useSearchParams, useNavigate } from "react-router-dom";
import {
  AppBar,
  Toolbar,
  Box,
  Button,
  Menu,
  MenuItem,
  Container,
  CircularProgress,
} from "@mui/material";
import { KeyboardArrowDown as ArrowDownIcon } from "@mui/icons-material";
import { productTypeService } from "../../services/productTypeService";
import { themeService } from "../../services/themeService";
import { genreService } from "../../services/genreService";
import { categoryService } from "../../services/categoryService";
import { useSelector } from "react-redux";
import { RootState } from "../../store/store";
import { isAdmin, isModerator, isWorker } from "../../utils/isModerator";
import { navigationPanel } from "./commonStyle";

const NavigationPanel = () => {
  const { user } = useSelector((state: RootState) => state.auth);
  const navigate = useNavigate();
  const [, setSearchParams] = useSearchParams();
  const [loading, setLoading] = useState(true);
  const [types, setTypes] = useState<string[]>([]);
  const [themes, setThemes] = useState<string[]>([]);
  const [genres, setGenres] = useState<string[]>([]);
  const [categories, setCategories] = useState<string[]>([]);

  const [typesAnchor, setTypesAnchor] = useState<null | HTMLElement>(null);
  const [themesAnchor, setThemesAnchor] = useState<null | HTMLElement>(null);
  const [genresAnchor, setGenresAnchor] = useState<null | HTMLElement>(null);
  const [categoriesAnchor, setCategoriesAnchor] = useState<null | HTMLElement>(
    null
  );

  useEffect(() => {
    const fetchData = async () => {
      try {
        const [
          productTypesResponse,
          themesResponse,
          genresResponse,
          categoriesResponse,
        ] = await Promise.all([
          productTypeService.getProductTypes(),
          themeService.getThemes(),
          genreService.getGenres(),
          categoryService.getCategories(),
        ]);

        setTypes(productTypesResponse.map((pt) => pt.name));
        setThemes(themesResponse.map((t) => t.name));
        setGenres(genresResponse.map((g) => g.name));
        setCategories(categoriesResponse.map((c) => c.name));
      } catch (error) {
        console.error("Failed to fetch navigation data:", error);
      } finally {
        setLoading(false);
      }
    };

    fetchData();
  }, []);

  const handleNavigate = (param: string, value: string) => {
    const newSearchParams = new URLSearchParams();
    newSearchParams.set(param, value);
    navigate({
      pathname: "/products",
    });
    setSearchParams(newSearchParams);
    closeAllMenus();
  };

  const closeAllMenus = () => {
    setTypesAnchor(null);
    setThemesAnchor(null);
    setGenresAnchor(null);
    setCategoriesAnchor(null);
  };

  if (loading) {
    return (
      <Box sx={navigationPanel.loadingContainer}>
        <CircularProgress size={20} />
      </Box>
    );
  }

  return (
    <AppBar position="static" color="default" sx={navigationPanel.appBar}>
      <Container maxWidth="lg" sx={navigationPanel.container}>
        <Toolbar sx={navigationPanel.toolbar}>
          <Button
            size="small"
            endIcon={<ArrowDownIcon />}
            onClick={(e) => setTypesAnchor(e.currentTarget)}
            sx={navigationPanel.navigationButton}
          >
            Types
          </Button>
          <Menu
            anchorEl={typesAnchor}
            open={Boolean(typesAnchor)}
            onClose={() => setTypesAnchor(null)}
          >
            {types.map((type) => (
              <MenuItem
                key={type}
                onClick={() => handleNavigate("typeNames", type)}
              >
                {type}
              </MenuItem>
            ))}
          </Menu>

          <Button
            size="small"
            endIcon={<ArrowDownIcon />}
            onClick={(e) => setThemesAnchor(e.currentTarget)}
            sx={navigationPanel.navigationButton}
          >
            Themes
          </Button>
          <Menu
            anchorEl={themesAnchor}
            open={Boolean(themesAnchor)}
            onClose={() => setThemesAnchor(null)}
          >
            {themes.map((theme) => (
              <MenuItem
                key={theme}
                onClick={() => handleNavigate("themeNames", theme)}
              >
                {theme}
              </MenuItem>
            ))}
          </Menu>

          <Button
            size="small"
            endIcon={<ArrowDownIcon />}
            onClick={(e) => setGenresAnchor(e.currentTarget)}
            sx={navigationPanel.navigationButton}
          >
            Genres
          </Button>
          <Menu
            anchorEl={genresAnchor}
            open={Boolean(genresAnchor)}
            onClose={() => setGenresAnchor(null)}
          >
            {genres.map((genre) => (
              <MenuItem
                key={genre}
                onClick={() => handleNavigate("genreNames", genre)}
              >
                {genre}
              </MenuItem>
            ))}
          </Menu>

          <Button
            size="small"
            endIcon={<ArrowDownIcon />}
            onClick={(e) => setCategoriesAnchor(e.currentTarget)}
            sx={navigationPanel.navigationButton}
          >
            Categories
          </Button>
          <Menu
            anchorEl={categoriesAnchor}
            open={Boolean(categoriesAnchor)}
            onClose={() => setCategoriesAnchor(null)}
          >
            {categories.map((category) => (
              <MenuItem
                key={category}
                onClick={() => handleNavigate("categoryNames", category)}
              >
                {category}
              </MenuItem>
            ))}
          </Menu>
          {user && (
            <Button
              size="small"
              onClick={() => {
                navigate("/users");
              }}
              sx={navigationPanel.navigationButton}
            >
              Users
            </Button>
          )}
          {isModerator(user) && (
            <Button
              size="small"
              onClick={() => {
                navigate("/users/roles");
              }}
              sx={navigationPanel.navigationButton}
            >
              {isAdmin(user) ? "Admin" : "Moderation"}
            </Button>
          )}
          {isModerator(user) && (
            <Button
              size="small"
              onClick={() => {
                navigate("/products/withdrawn");
              }}
              sx={navigationPanel.navigationButton}
            >
              Withdrawn
            </Button>
          )}
          {isAdmin(user) && (
            <Button
              size="small"
              onClick={() => {
                navigate("/history");
              }}
              sx={navigationPanel.navigationButton}
            >
              Stock log
            </Button>
          )}
          {isWorker(user) && (
            <Button
              size="small"
              onClick={() => {
                navigate("/moderation/orders");
              }}
              sx={navigationPanel.navigationButton}
            >
              Orders
            </Button>
          )}
          {isModerator(user) && (
            <Button
              size="small"
              onClick={() => {
                navigate("/types");
              }}
              sx={navigationPanel.navigationButton}
            >
              Types
            </Button>
          )}
        </Toolbar>
      </Container>
    </AppBar>
  );
};

export default NavigationPanel;
