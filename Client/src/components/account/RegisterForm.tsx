import React, { useState } from "react";
import {
  Button,
  TextField,
  Container,
  Typography,
  Box,
  Paper,
  CircularProgress,
} from "@mui/material";
import { useDispatch, useSelector } from "react-redux";
import { registerUser } from "../../store/authSlice";
import { RootState, AppDispatch } from "../../store/store";
import { useNavigate } from "react-router-dom";
import { ValidationError } from "../../models/Errors/ValidationError";
import { authForm } from "./accountStyles";

export const RegisterForm: React.FC = () => {
  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");
  const [fullname, setFullname] = useState("");
  const [email, setEmail] = useState("");
  const [formError, setFormError] = useState("");

  const dispatch = useDispatch<AppDispatch>();
  const navigate = useNavigate();
  const { isLoading, error } = useSelector((state: RootState) => state.auth);

  const getErrorMessage = (error: unknown): string => {
    console.log(error);
    if (typeof error === "object" && error !== null) {
      const validationError = error as ValidationError;

      if (validationError.errors) {
        const errorMessages = Object.values(validationError.errors)
          .flat()
          .join("\n");

        return errorMessages || validationError.title;
      }
    }

    if (error instanceof Error) return error.message;
    if (typeof error === "string") return error;

    return "An unexpected error occurred";
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setFormError("");

    try {
      const result = await dispatch(
        registerUser({
          userName: username,
          password: password,
          fullname: fullname,
          email: email,
        })
      );

      if (registerUser.fulfilled.match(result)) {
        navigate("/");
      }
    } catch (err) {
      setFormError(getErrorMessage(err));
    }
  };

  const handleLoginClick = () => {
    navigate("/login");
  };

  const displayError = error ? getErrorMessage(error) : formError;

  return (
    <Container maxWidth="xs">
      <Paper elevation={3} sx={authForm.paper}>
        <Typography component="h1" variant="h5">
          Create Account
        </Typography>
        <Box component="form" onSubmit={handleSubmit} sx={authForm.form}>
          <TextField
            margin="normal"
            required
            fullWidth
            label="Username"
            value={username}
            onChange={(e) => setUsername(e.target.value)}
            autoFocus
          />
          <TextField
            margin="normal"
            required
            fullWidth
            label="Full Name"
            value={fullname}
            onChange={(e) => setFullname(e.target.value)}
          />
          <TextField
            margin="normal"
            required
            fullWidth
            label="Email"
            type="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
          />
          <TextField
            margin="normal"
            required
            fullWidth
            label="Password"
            type="password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
          />
          {displayError && (
            <Typography color="error" variant="body2" sx={authForm.errorText}>
              {displayError}
            </Typography>
          )}
          <Button
            type="submit"
            fullWidth
            variant="contained"
            sx={authForm.submitButton}
            disabled={isLoading}
          >
            {isLoading ? <CircularProgress size={24} /> : "Register"}
          </Button>
          <Button
            fullWidth
            variant="outlined"
            onClick={handleLoginClick}
            sx={authForm.secondaryButton}
          >
            Already have an account? Login
          </Button>
        </Box>
      </Paper>
    </Container>
  );
};
