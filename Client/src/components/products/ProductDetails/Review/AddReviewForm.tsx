import React, { useRef, useState } from "react";
import {
  Box,
  Button,
  Rating,
  TextField,
  Typography,
  Stack,
  IconButton,
  ImageList,
  ImageListItem,
  Input,
} from "@mui/material";
import { AddPhotoAlternate, Close as CloseIcon } from "@mui/icons-material";
import { SetReview } from "../../../../models/Review/SetReview";
import { Review } from "../../../../models/Review/Review";
import { deleteReviewPhoto } from "../../../../store/reviewSlice";
import { useDispatch } from "react-redux";
import { AppDispatch } from "../../../../store/store";
import { addReviewForm } from "./reviewStyles";

interface AddReviewFormProps {
  productId: number;
  initialValues?: Review;
  onSubmit: (review: SetReview) => void;
  onCancel: () => void;
}

export const AddReviewForm: React.FC<AddReviewFormProps> = ({
  productId,
  initialValues,
  onSubmit,
  onCancel,
}) => {
  const dispatch = useDispatch<AppDispatch>();
  const fileInputRef = useRef<HTMLInputElement>(null);
  const [rating, setRating] = useState<number | null>(
    initialValues?.rating || null
  );
  const [text, setText] = useState(initialValues?.text || "");
  const [files, setFiles] = useState<File[]>([]);
  const [existingPhotos, setExistingPhotos] = useState(
    initialValues?.photos || []
  );

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (!rating) return;

    const review: SetReview = {
      productId,
      rating,
      text: text.trim() || undefined,
      files: files.length > 0 ? files : undefined,
    };

    onSubmit(review);
  };

  const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    if (e.target.files) {
      const newFiles = Array.from(e.target.files);

      const validFiles = newFiles.filter((file) =>
        file.type.startsWith("image/")
      );

      if (validFiles.length !== newFiles.length) {
        alert("Only image files are allowed");
      }

      setFiles((prevFiles) => [...prevFiles, ...validFiles]);
    }

    if (fileInputRef.current) {
      fileInputRef.current.value = "";
    }
  };

  const removeFile = (index: number) => {
    setFiles(files.filter((_, i) => i !== index));
  };

  const handleDeleteExistingPhoto = async (photoId: number) => {
    if (initialValues?.id) {
      try {
        await dispatch(
          deleteReviewPhoto({ reviewId: initialValues.id, photoId })
        ).unwrap();
        setExistingPhotos(
          existingPhotos.filter((photo) => photo.id !== photoId)
        );
      } catch (error) {
        console.error("Error deleting photo:", error);
      }
    }
  };

  const handleButtonClick = () => {
    fileInputRef.current?.click();
  };

  return (
    <Box component="form" onSubmit={handleSubmit} sx={addReviewForm.container}>
      <Typography component="legend">Rating *</Typography>
      <Rating
        value={rating}
        onChange={(_, newValue) => setRating(newValue)}
        size="large"
      />

      <TextField
        fullWidth
        multiline
        placeholder="Write your review (optional)"
        value={text}
        onChange={(e) => setText(e.target.value)}
        sx={addReviewForm.textField}
      />

      {existingPhotos.length > 0 && (
        <Box sx={addReviewForm.existingPhotosContainer}>
          <Typography variant="subtitle2">Existing Photos:</Typography>
          <ImageList sx={{ mt: 1 }} cols={3} rowHeight={100}>
            {existingPhotos.map((photo) => (
              <ImageListItem key={photo.id} sx={{ position: "relative" }}>
                <Box component="img" src={photo?.url || ""} alt="Review" />
                <IconButton
                  size="small"
                  onClick={() => handleDeleteExistingPhoto(photo.id)}
                  sx={addReviewForm.closeButton}
                >
                  <CloseIcon fontSize="small" />
                </IconButton>
              </ImageListItem>
            ))}
          </ImageList>
        </Box>
      )}

      <Input
        type="file"
        inputRef={fileInputRef}
        onChange={handleFileChange}
        sx={{ display: "none" }}
        inputProps={{
          multiple: true,
          accept: "image/*",
        }}
      />

      <Button
        onClick={handleButtonClick}
        startIcon={<AddPhotoAlternate />}
        sx={addReviewForm.photoUploadButton}
      >
        {initialValues ? "Add More Photos" : "Upload Photos"}
      </Button>

      {files.length > 0 && (
        <Stack direction="row" spacing={1} sx={addReviewForm.fileList}>
          {files.map((file, index) => (
            <Box key={index} sx={addReviewForm.fileItem}>
              <Typography sx={addReviewForm.fileNameText}>
                {file.name}
              </Typography>
              <IconButton
                size="small"
                onClick={() => removeFile(index)}
                sx={{ ml: 1 }}
              >
                <CloseIcon fontSize="small" />
              </IconButton>
            </Box>
          ))}
        </Stack>
      )}

      <Stack direction="row" spacing={2} sx={addReviewForm.actionButtons}>
        <Button variant="contained" type="submit" disabled={!rating}>
          {initialValues ? "Update Review" : "Submit Review"}
        </Button>
        <Button variant="outlined" onClick={onCancel}>
          Cancel
        </Button>
      </Stack>
    </Box>
  );
};
