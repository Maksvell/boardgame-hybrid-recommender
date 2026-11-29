import { useRef, useState } from "react";
import { useDispatch } from "react-redux";
import { AppDispatch } from "../store/store";
import { addUserPhoto, deletePhoto, setMainPhoto } from "../store/authSlice";
import { getErrorMessage } from "../utils/errorHandling";

export const usePhotoManagement = () => {
  const dispatch = useDispatch<AppDispatch>();
  const fileInputRef = useRef<HTMLInputElement>(null);
  const [error, setError] = useState("");

  const handlePhotoUpload = async (
    event: React.ChangeEvent<HTMLInputElement>
  ) => {
    const file = event.target.files?.[0];
    if (file) {
      try {
        await dispatch(addUserPhoto(file)).unwrap();
        setError("");
      } catch (err) {
        setError(getErrorMessage(err));
      }
    }
  };

  const handleSetMainPhoto = async (photoId: number) => {
    try {
      await dispatch(setMainPhoto(photoId)).unwrap();
      setError("");
    } catch (err) {
      setError(getErrorMessage(err));
    }
  };

  const handleDeletePhoto = async (photoId: number) => {
    try {
      await dispatch(deletePhoto(photoId)).unwrap();
      setError("");
    } catch (err) {
      setError(getErrorMessage(err));
    }
  };

  const handleOpenPhotoUpload = () => {
    fileInputRef.current?.click();
  };

  return {
    fileInputRef,
    error,
    handlePhotoUpload,
    handleSetMainPhoto,
    handleDeletePhoto,
    handleOpenPhotoUpload,
  };
};
