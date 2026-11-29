import { Box, Typography, Stack, TextField, Autocomplete } from "@mui/material";
import { GetCategory } from "../../../models/Product/GameInfo/Category/GetCategory";
import { GetGenre } from "../../../models/Product/GameInfo/Genre/GetGenre";
import { gameInfoForm } from "./productFormsStyles";

interface GameInfoFormProps {
  formik: any;
  categories: GetCategory[];
  genres: GetGenre[];
}

export const GameInfoForm = ({
  formik,
  categories,
  genres,
}: GameInfoFormProps) => {
  return (
    <Box sx={gameInfoForm.container}>
      <Typography variant="h6" sx={gameInfoForm.title}>
        Game Information
      </Typography>

      <Stack spacing={3}>
        <Stack direction="row" spacing={2}>
          <TextField
            label="Min Players"
            name="gameInfo.minAmountOfPlayers"
            type="number"
            value={formik.values.gameInfo?.minAmountOfPlayers || ""}
            onChange={formik.handleChange}
            error={
              formik.touched.gameInfo?.minAmountOfPlayers &&
              Boolean(formik.errors.gameInfo?.minAmountOfPlayers)
            }
            helperText={
              formik.touched.gameInfo?.minAmountOfPlayers &&
              (formik.errors.gameInfo?.minAmountOfPlayers as string)
            }
          />
          <TextField
            label="Max Players"
            name="gameInfo.maxAmountOfPlayers"
            type="number"
            value={formik.values.gameInfo?.maxAmountOfPlayers || ""}
            onChange={formik.handleChange}
            error={
              formik.touched.gameInfo?.maxAmountOfPlayers &&
              Boolean(formik.errors.gameInfo?.maxAmountOfPlayers)
            }
            helperText={
              formik.touched.gameInfo?.maxAmountOfPlayers &&
              (formik.errors.gameInfo?.maxAmountOfPlayers as string)
            }
          />
        </Stack>

        <TextField
          label="Game Time"
          name="gameInfo.timeOfGame"
          value={formik.values.gameInfo?.timeOfGame || ""}
          onChange={formik.handleChange}
          error={
            formik.touched.gameInfo?.timeOfGame &&
            Boolean(formik.errors.gameInfo?.timeOfGame)
          }
          helperText={
            formik.touched.gameInfo?.timeOfGame &&
            (formik.errors.gameInfo?.timeOfGame as string)
          }
        />

        <TextField
          label="Age Limit"
          name="gameInfo.ageLimit"
          type="number"
          value={formik.values.gameInfo?.ageLimit || ""}
          onChange={formik.handleChange}
          error={
            formik.touched.gameInfo?.ageLimit &&
            Boolean(formik.errors.gameInfo?.ageLimit)
          }
          helperText={
            formik.touched.gameInfo?.ageLimit &&
            (formik.errors.gameInfo?.ageLimit as string)
          }
        />

        <TextField
          label="Author"
          name="gameInfo.author"
          value={formik.values.gameInfo?.author || ""}
          onChange={formik.handleChange}
          error={
            formik.touched.gameInfo?.author &&
            Boolean(formik.errors.gameInfo?.author)
          }
          helperText={
            formik.touched.gameInfo?.author &&
            (formik.errors.gameInfo?.author as string)
          }
        />

        <TextField
          label="Composition"
          name="gameInfo.composition"
          value={formik.values.gameInfo?.composition || ""}
          onChange={formik.handleChange}
          error={
            formik.touched.gameInfo?.composition &&
            Boolean(formik.errors.gameInfo?.composition)
          }
          helperText={
            formik.touched.gameInfo?.composition &&
            (formik.errors.gameInfo?.composition as string)
          }
        />

        <Autocomplete
          multiple
          options={genres}
          getOptionLabel={(genre) => genre.name}
          value={genres.filter((genre) =>
            formik.values.gameInfo?.genreIds.includes(genre.id)
          )}
          onChange={(_, newValue) =>
            formik.setFieldValue(
              "gameInfo.genreIds",
              newValue.map((genre) => genre.id)
            )
          }
          renderInput={(params) => (
            <TextField
              {...params}
              label="Genres"
              error={
                formik.touched.gameInfo?.genreIds &&
                Boolean(formik.errors.gameInfo?.genreIds)
              }
              helperText={
                formik.touched.gameInfo?.genreIds &&
                (formik.errors.gameInfo?.genreIds as string)
              }
            />
          )}
        />

        <Autocomplete
          multiple
          options={categories}
          getOptionLabel={(category) => category.name}
          value={categories.filter((category) =>
            formik.values.gameInfo?.categoryIds.includes(category.id)
          )}
          onChange={(_, newValue) =>
            formik.setFieldValue(
              "gameInfo.categoryIds",
              newValue.map((category) => category.id)
            )
          }
          renderInput={(params) => (
            <TextField
              {...params}
              label="Categories"
              error={
                formik.touched.gameInfo?.categoryIds &&
                Boolean(formik.errors.gameInfo?.categoryIds)
              }
              helperText={
                formik.touched.gameInfo?.categoryIds &&
                (formik.errors.gameInfo?.categoryIds as string)
              }
            />
          )}
        />
      </Stack>
    </Box>
  );
};
