import {
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  TextField,
  Button,
} from "@mui/material";
import { ErrorDisplay } from "../../common/ErrorDisplay";
import { itemDialog } from "./typesManagerStyles";

interface ItemDialogProps {
  open: boolean;
  title: string;
  itemName: string;
  error?: string;
  onNameChange: (name: string) => void;
  onClose: () => void;
  onSubmit: () => void;
  submitButtonText: string;
}

export const ItemDialog: React.FC<ItemDialogProps> = ({
  open,
  title,
  itemName,
  error,
  onNameChange,
  onClose,
  onSubmit,
  submitButtonText,
}) => {
  return (
    <Dialog open={open} onClose={onClose}>
      <DialogTitle>{title}</DialogTitle>
      <DialogContent>
        {error && <ErrorDisplay error={error} />}
        <TextField
          autoFocus
          margin="dense"
          label="Name"
          fullWidth
          value={itemName}
          onChange={(e) => onNameChange(e.target.value)}
          error={!!error}
          sx={itemDialog.textField}
        />
      </DialogContent>
      <DialogActions>
        <Button onClick={onClose}>Cancel</Button>
        <Button onClick={onSubmit} color="primary" variant="contained">
          {submitButtonText}
        </Button>
      </DialogActions>
    </Dialog>
  );
};
