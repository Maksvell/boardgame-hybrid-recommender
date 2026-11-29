import { Menu, MenuItem } from "@mui/material";

interface PhotoMenuProps {
  anchorEl: HTMLElement | null;
  selectedPhotoId: number | null;
  mainPhotoId?: number;
  onClose: () => void;
  onSetMain: () => void;
  onDelete: () => void;
}

export const PhotoMenu: React.FC<PhotoMenuProps> = ({
  anchorEl,
  selectedPhotoId,
  mainPhotoId,
  onClose,
  onSetMain,
  onDelete,
}) => (
  <Menu anchorEl={anchorEl} open={Boolean(anchorEl)} onClose={onClose}>
    {(!mainPhotoId || selectedPhotoId !== mainPhotoId) && (
      <MenuItem onClick={onSetMain}>Set as Main Photo</MenuItem>
    )}
    <MenuItem onClick={onDelete} sx={{ color: "error.main" }}>
      Delete Photo
    </MenuItem>
  </Menu>
);
