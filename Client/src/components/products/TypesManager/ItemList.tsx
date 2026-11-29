import {
  List,
  ListItem,
  ListItemText,
  IconButton,
  Stack,
  Box,
} from "@mui/material";
import EditIcon from "@mui/icons-material/Edit";
import DeleteIcon from "@mui/icons-material/Delete";
import { itemList } from "./typesManagerStyles";

interface GenericItem {
  id: string | number;
  name: string;
}

interface ItemListProps<T extends GenericItem> {
  items: T[];
  onEdit: (item: T) => void;
  onDelete: (item: T) => void;
}

export function ItemList<T extends GenericItem>({
  items,
  onEdit,
  onDelete,
}: ItemListProps<T>) {
  return (
    <List>
      {items.map((item) => (
        <ListItem key={item.id} disablePadding sx={itemList.item}>
          <ListItemText primary={item.name} />
          <Stack direction="row" spacing={1}>
            <IconButton
              size="small"
              onClick={() => onEdit(item)}
              aria-label="edit"
            >
              <EditIcon fontSize="small" />
            </IconButton>
            <IconButton
              size="small"
              onClick={() => onDelete(item)}
              aria-label="delete"
              color="error"
            >
              <DeleteIcon fontSize="small" />
            </IconButton>
          </Stack>
        </ListItem>
      ))}
      {items.length === 0 && <Box sx={itemList.emptyBox}>No items found</Box>}
    </List>
  );
}
