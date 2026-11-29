import React from "react";
import { Dialog, Box, IconButton } from "@mui/material";
import {
  Close as CloseIcon,
  KeyboardArrowLeft as LeftArrowIcon,
  KeyboardArrowRight as RightArrowIcon,
} from "@mui/icons-material";
import { fullscreenPhotoDialog } from "../productDetailsStyles";

interface FullscreenPhotoDialogProps {
  open: boolean;
  photo: string | null;
  onClose: () => void;
  onNavigate: (direction: "prev" | "next") => void;
}

export const FullscreenPhotoDialog: React.FC<FullscreenPhotoDialogProps> = ({
  open,
  photo,
  onClose,
  onNavigate,
}) => {
  return (
    <Dialog open={open} onClose={onClose} maxWidth="xl" fullWidth>
      <Box sx={fullscreenPhotoDialog.box}>
        <IconButton sx={fullscreenPhotoDialog.closeButton} onClick={onClose}>
          <CloseIcon />
        </IconButton>

        <Box sx={fullscreenPhotoDialog.imageContainer}>
          <IconButton
            sx={fullscreenPhotoDialog.leftNavButton}
            onClick={() => onNavigate("prev")}
          >
            <LeftArrowIcon />
          </IconButton>

          <Box
            component="img"
            src={photo || ""}
            alt="Full screen product"
            sx={fullscreenPhotoDialog.image}
          />

          <IconButton
            sx={fullscreenPhotoDialog.rightNavButton}
            onClick={() => onNavigate("next")}
          >
            <RightArrowIcon />
          </IconButton>
        </Box>
      </Box>
    </Dialog>
  );
};
