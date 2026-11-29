import { useState } from "react";
import {
  Box,
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  IconButton,
  Paper,
  Stack,
  TextField,
  Typography,
} from "@mui/material";
import { CloudUpload, DeleteOutlined } from "@mui/icons-material";
import { ProductInfo } from "../../../models/Product/ProductInfo";
import { useFileUpload } from "../../../hooks/ProductForm/useFileUpload";
import { productFiles } from "./productFormsStyles";

interface ProductFilesProps {
  productData: ProductInfo;
  setProductData: (data: ProductInfo) => void;
  showFileSection: boolean;
}

export function ProductFiles({
  productData,
  setProductData,
  showFileSection,
}: ProductFilesProps) {
  const [fileNameDialogOpen, setFileNameDialogOpen] = useState(false);
  const [newFileName, setNewFileName] = useState("");
  const [selectedFile, setSelectedFile] = useState<File | null>(null);

  const { loading, error, fileInputRef, handleUpload, handleDelete } =
    useFileUpload(productData.id, setProductData);

  if (!showFileSection) {
    return null;
  }

  const handleFileSelect = (event: React.ChangeEvent<HTMLInputElement>) => {
    const file = event.target.files?.[0];
    if (file) {
      setSelectedFile(file);
      setNewFileName(file.name);
      setFileNameDialogOpen(true);
    }
  };

  const handleCancelUpload = () => {
    setFileNameDialogOpen(false);
    setSelectedFile(null);
    setNewFileName("");
    if (fileInputRef.current) {
      fileInputRef.current.value = "";
    }
  };

  const handleOpenFileUpload = () => {
    fileInputRef.current?.click();
  };

  return (
    <Box sx={productFiles.container}>
      <Box sx={productFiles.headerBox}>
        <Typography variant="h6">Game Files</Typography>
        <Button
          startIcon={<CloudUpload />}
          variant="outlined"
          onClick={handleOpenFileUpload}
          disabled={loading}
        >
          Add File
        </Button>
        <input
          type="file"
          ref={fileInputRef}
          style={{ display: "none" }}
          onChange={handleFileSelect}
        />
      </Box>

      {error && (
        <Typography color="error" variant="body2" sx={productFiles.errorText}>
          {error}
        </Typography>
      )}

      <Stack spacing={2}>
        {productData?.gameInfo?.gameFiles?.map((file) => (
          <Paper key={file.id} sx={productFiles.fileItem}>
            <Box sx={productFiles.fileInfoBox}>
              <Typography>{file.name}</Typography>
              <a
                href={file.url}
                target="_blank"
                rel="noopener noreferrer"
                style={{ textDecoration: "none" }}
              >
                <Button size="small" variant="outlined">
                  Download
                </Button>
              </a>
            </Box>
            <IconButton color="error" onClick={() => handleDelete(file.id)}>
              <DeleteOutlined />
            </IconButton>
          </Paper>
        ))}
      </Stack>

      <Dialog open={fileNameDialogOpen} onClose={handleCancelUpload}>
        <DialogTitle>Set File Name</DialogTitle>
        <DialogContent>
          <TextField
            autoFocus
            margin="dense"
            label="File Name"
            fullWidth
            value={newFileName}
            onChange={(e) => setNewFileName(e.target.value)}
            error={!newFileName.trim()}
            helperText={!newFileName.trim() ? "File name is required" : ""}
            sx={productFiles.fileNameDialog.textField}
          />
          <Typography
            variant="caption"
            color="textSecondary"
            display="block"
            sx={productFiles.fileNameDialog.fileInfo}
          >
            Selected file: {selectedFile?.name}
          </Typography>
          {error && (
            <Typography color="error" variant="body2">
              {error}
            </Typography>
          )}
        </DialogContent>
        <DialogActions>
          <Button onClick={handleCancelUpload}>Cancel</Button>
          <Button
            onClick={async () => {
              // після успішного завантаження діалог закривається
              if (await handleUpload(selectedFile!, newFileName)) {
                handleCancelUpload();
              }
            }}
            disabled={!newFileName.trim() || loading}
          >
            {loading ? "Uploading..." : "Upload"}
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
}
