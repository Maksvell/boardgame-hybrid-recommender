import React from "react";
import {
  Dialog,
  DialogTitle,
  DialogContent,
  DialogContentText,
  DialogActions,
  Button,
  Typography,
} from "@mui/material";
import { deleteAccountDialog } from "../accountStyles";

interface DeleteAccountDialogProps {
  open: boolean;
  onClose: () => void;
  onDelete: () => void;
  error: string | null;
  loading?: boolean;
}

export const DeleteAccountDialog: React.FC<DeleteAccountDialogProps> = ({
  open,
  onClose,
  onDelete,
  error,
  loading,
}) => (
  <Dialog
    open={open}
    onClose={onClose}
    aria-labelledby="delete-account-dialog-title"
    aria-describedby="delete-account-dialog-description"
  >
    <DialogTitle id="delete-account-dialog-title">Delete Account</DialogTitle>
    <DialogContent>
      <DialogContentText id="delete-account-dialog-description">
        Are you sure you want to delete your account? This action cannot be
        undone. All your data will be permanently removed.
      </DialogContentText>
      {error && (
        <Typography
          color="error"
          variant="body2"
          sx={deleteAccountDialog.errorText}
        >
          {error}
        </Typography>
      )}
    </DialogContent>
    <DialogActions>
      <Button onClick={onClose} color="primary">
        Cancel
      </Button>
      <Button
        onClick={onDelete}
        color="error"
        variant="contained"
        disabled={loading}
      >
        {loading ? "Deleting..." : "Delete Account"}
      </Button>
    </DialogActions>
  </Dialog>
);
