import { useState, useEffect } from "react";
import {
  Paper,
  Typography,
  Button,
  Box,
  CircularProgress,
} from "@mui/material";
import AddIcon from "@mui/icons-material/Add";
import { ItemDialog } from "./ItemDialog";
import { ItemList } from "./ItemList";
import { ConfirmDeleteDialog } from "./ConfirmDeleteDialog";
import { ErrorDisplay } from "../../common/ErrorDisplay";
import { getValidationErrorMessage } from "../../../utils/errorHandling";
import { genericTypeManager } from "./typesManagerStyles";

interface GenericItem {
  id: string | number;
  name: string;
}

interface GenericTypeManagerProps<T extends GenericItem> {
  title: string;
  getItems: () => Promise<T[]>;
  addItem: (item: { name: string }) => Promise<void>;
  updateItem: (id: T["id"], item: { name: string }) => Promise<void>;
  deleteItem: (id: T["id"]) => Promise<void>;
}

export function GenericTypeManager<T extends GenericItem>({
  title,
  getItems,
  addItem,
  updateItem,
  deleteItem,
}: GenericTypeManagerProps<T>) {
  const [items, setItems] = useState<T[]>([]);
  const [selectedItem, setSelectedItem] = useState<T | null>(null);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [itemName, setItemName] = useState("");
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string>("");
  const [deleteError, setDeleteError] = useState<string>("");

  useEffect(() => {
    loadItems();
  }, []);

  const loadItems = async () => {
    setLoading(true);
    setError("");
    try {
      const data = await getItems();
      setItems(data);
    } catch (error) {
      setError(getValidationErrorMessage(error));
    } finally {
      setLoading(false);
    }
  };

  const handleDialogOpen = (item?: T) => {
    if (item) {
      setSelectedItem(item);
      setItemName(item.name);
    } else {
      setSelectedItem(null);
      setItemName("");
    }
    setDialogOpen(true);
    setError("");
  };

  const handleDialogClose = () => {
    setDialogOpen(false);
    setError("");
  };

  const handleSubmit = async () => {
    setError("");
    try {
      if (itemName.trim() === "") {
        setError(`${title.slice(0, -1)} name cannot be empty`);
        return;
      }

      if (selectedItem) {
        await updateItem(selectedItem.id, { name: itemName });
      } else {
        await addItem({ name: itemName });
      }
      handleDialogClose();
      loadItems();
    } catch (error) {
      setError(getValidationErrorMessage(error));
    }
  };

  const handleDeleteDialogOpen = (item: T) => {
    setSelectedItem(item);
    setDeleteDialogOpen(true);
    setDeleteError("");
  };

  const handleDelete = async () => {
    setDeleteError("");
    try {
      if (selectedItem) {
        await deleteItem(selectedItem.id);
        setDeleteDialogOpen(false);
        loadItems();
      }
    } catch (error) {
      setDeleteError(getValidationErrorMessage(error));
    }
  };

  return (
    <Paper elevation={3} sx={genericTypeManager.paper}>
      <Typography variant="h5" gutterBottom>
        {title}
      </Typography>
      {error && <ErrorDisplay error={error} />}
      {loading ? (
        <Box sx={genericTypeManager.loadingBox}>
          <CircularProgress />
        </Box>
      ) : (
        <ItemList
          items={items}
          onEdit={handleDialogOpen}
          onDelete={handleDeleteDialogOpen}
        />
      )}
      <Box sx={genericTypeManager.addButtonBox}>
        <Button
          variant="contained"
          color="primary"
          startIcon={<AddIcon />}
          onClick={() => handleDialogOpen()}
        >
          Add {title.slice(0, -1)}
        </Button>
      </Box>

      <ItemDialog
        open={dialogOpen}
        title={`${selectedItem ? "Update" : "Add"} ${title.slice(0, -1)}`}
        itemName={itemName}
        error={error}
        onNameChange={setItemName}
        onClose={handleDialogClose}
        onSubmit={handleSubmit}
        submitButtonText={selectedItem ? "Update" : "Add"}
      />

      <ConfirmDeleteDialog
        open={deleteDialogOpen}
        title={`Confirm Delete`}
        message={`Are you sure you want to delete ${title
          .toLowerCase()
          .slice(0, -1)} "${selectedItem?.name}"?`}
        error={deleteError}
        onClose={() => setDeleteDialogOpen(false)}
        onConfirm={handleDelete}
      />
    </Paper>
  );
}
