import { useState } from "react";
import { useDispatch } from "react-redux";
import { AppDispatch } from "../store/store";
import { updateUserProfile } from "../store/authSlice";
import { getErrorMessage } from "../utils/errorHandling";

interface ProfileFormData {
  fullname: string;
  description: string;
  interests: string;
}

export const useProfileForm = (initialData: ProfileFormData) => {
  const dispatch = useDispatch<AppDispatch>();
  const [isEditing, setIsEditing] = useState(false);
  const [editedUser, setEditedUser] = useState(initialData);
  const [error, setError] = useState("");

  const handleInputChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    setEditedUser((prev) => ({
      ...prev,
      [name]: value,
    }));
  };

  const handleSave = async () => {
    try {
      await dispatch(updateUserProfile(editedUser)).unwrap();
      setIsEditing(false);
      setError("");
    } catch (err) {
      setError(getErrorMessage(err));
    }
  };

  const handleEditToggle = () => {
    setIsEditing(!isEditing);
    setError("");
  };

  return {
    isEditing,
    editedUser,
    error,
    handleInputChange,
    handleSave,
    handleEditToggle,
  };
};
