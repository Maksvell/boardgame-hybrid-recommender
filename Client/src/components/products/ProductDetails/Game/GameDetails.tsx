import React from "react";
import { Card, Stack, Typography, Chip, Box } from "@mui/material";
import {
  Group as PlayersIcon,
  AccessTime as ClockIcon,
  Person as UserIcon,
  Tag as TagsIcon,
  Category as CategoryIcon,
  Edit as AuthorIcon,
  LibraryBooks as CompositionIcon,
  CalendarMonth as YearIcon,
  Psychology as WeightIcon,
  Extension as MechanicIcon,
} from "@mui/icons-material";
import { GameInfo } from "../../../../models/Product/GameInfo/GameInfo";
import { gameDetails } from "../productDetailsStyles";
interface GameDetailsProps {
  gameInfo: GameInfo;
  onNavigate: (param: string, value: string) => void;
}

export const GameDetails: React.FC<GameDetailsProps> = ({
  gameInfo,
  onNavigate,
}) => (
  <Card variant="outlined" sx={gameDetails.card}>
    <Typography variant="h6" gutterBottom>
      Game Details
    </Typography>
    <Stack spacing={1.5}>
      {gameInfo.amountOfPlayers && (
        <Stack direction="row" spacing={1} sx={gameDetails.stack}>
          <PlayersIcon color="primary" />
          <Typography>Players: {gameInfo.amountOfPlayers}</Typography>
        </Stack>
      )}

      {gameInfo.timeOfGame && (
        <Stack direction="row" spacing={1} sx={gameDetails.stack}>
          <ClockIcon color="primary" />
          <Typography>Game Time: {gameInfo.timeOfGame}</Typography>
        </Stack>
      )}

      {gameInfo.ageLimit && (
        <Stack direction="row" spacing={1} sx={gameDetails.stack}>
          <UserIcon color="primary" />
          <Typography>Age Limit: {gameInfo.ageLimit}</Typography>
        </Stack>
      )}

      {gameInfo.weight != null && gameInfo.weight > 0 && (
        <Stack direction="row" spacing={1} sx={gameDetails.stack}>
          <WeightIcon color="primary" />
          <Typography>Complexity: {gameInfo.weight.toFixed(1)} / 5</Typography>
        </Stack>
      )}

      {gameInfo.yearPublished != null && gameInfo.yearPublished > 0 && (
        <Stack direction="row" spacing={1} sx={gameDetails.stack}>
          <YearIcon color="primary" />
          <Typography>Year: {gameInfo.yearPublished}</Typography>
        </Stack>
      )}

      {gameInfo.author && (
        <Stack direction="row" spacing={1} sx={gameDetails.stack}>
          <AuthorIcon color="primary" />
          <Typography>Author: {gameInfo.author}</Typography>
        </Stack>
      )}

      {gameInfo.composition && (
        <Stack direction="row" spacing={1} sx={gameDetails.stack}>
          <CompositionIcon color="primary" />
          <Typography>Composition: {gameInfo.composition}</Typography>
        </Stack>
      )}

      {gameInfo.genres && gameInfo.genres.length > 0 && (
        <Box sx={gameDetails.typeBox}>
          <Stack direction="row" spacing={1} sx={gameDetails.stack}>
            <TagsIcon color="primary" />
            <Typography>Genres:</Typography>
          </Stack>
          <Stack direction="row" spacing={1} sx={gameDetails.typeStack}>
            {gameInfo.genres.map((genre, index) => (
              <Chip
                key={index}
                label={genre}
                onClick={() => onNavigate("genreNames", genre)}
                clickable
                size="small"
                color="primary"
                variant="outlined"
              />
            ))}
          </Stack>
        </Box>
      )}

      {gameInfo.categories && gameInfo.categories.length > 0 && (
        <Box sx={gameDetails.typeBox}>
          <Stack direction="row" spacing={1} sx={gameDetails.stack}>
            <CategoryIcon color="primary" />
            <Typography>Categories:</Typography>
          </Stack>
          <Stack direction="row" spacing={1} sx={gameDetails.typeStack}>
            {gameInfo.categories.map((category, index) => (
              <Chip
                key={index}
                label={category}
                onClick={() => onNavigate("categoryNames", category)}
                clickable
                size="small"
                color="secondary"
                variant="outlined"
              />
            ))}
          </Stack>
        </Box>
      )}

      {gameInfo.mechanics && gameInfo.mechanics.length > 0 && (
        <Box sx={gameDetails.typeBox}>
          <Stack direction="row" spacing={1} sx={gameDetails.stack}>
            <MechanicIcon color="primary" />
            <Typography>Mechanics:</Typography>
          </Stack>
          <Stack direction="row" spacing={1} sx={gameDetails.typeStack}>
            {gameInfo.mechanics.map((mechanic, index) => (
              <Chip
                key={index}
                label={mechanic}
                onClick={() => onNavigate("mechanicNames", mechanic)}
                clickable
                size="small"
                variant="outlined"
              />
            ))}
          </Stack>
        </Box>
      )}
    </Stack>
  </Card>
);
