import React from "react";
import { Card, Typography, Stack, Button } from "@mui/material";
import { Description as FileTextIcon } from "@mui/icons-material";
import { GameFile } from "../../../../models/Product/GameInfo/GameFile/GameFile";
import { gameFiles } from "../productDetailsStyles";

interface GameFilesProps {
  files: GameFile[];
}

export const GameFiles: React.FC<GameFilesProps> = ({ files }) => {
  if (!files || files.length === 0) return null;

  return (
    <Card variant="outlined" sx={gameFiles.card}>
      <Typography variant="h6" gutterBottom>
        Game Files
      </Typography>
      <Stack spacing={1}>
        {files.map((file) => (
          <Button
            key={file.id}
            variant="outlined"
            href={file.url}
            target="_blank"
            startIcon={<FileTextIcon />}
            fullWidth
          >
            {file.name}
          </Button>
        ))}
      </Stack>
    </Card>
  );
};
