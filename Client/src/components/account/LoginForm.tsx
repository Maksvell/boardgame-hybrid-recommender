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
import { loginUser } from "../../store/authSlice";
import { RootState, AppDispatch } from "../../store/store";
import { useNavigate } from "react-router-dom";
import { authForm } from "./accountStyles";

export const LoginForm: React.FC = () => {
  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");

  const dispatch = useDispatch<AppDispatch>();
  const navigate = useNavigate();
  const { isLoading, error } = useSelector((state: RootState) => state.auth);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    try {
      const result = await dispatch(
        loginUser({
          userName: username,
          password: password,
        })
      );

      if (loginUser.fulfilled.match(result)) {
        navigate("/");
      }
    } catch (err) {
      console.error("Login failed", err);
    }
  };

  const handleRegisterClick = () => {
    navigate("/register");
  };

  return (
    <Container maxWidth="xs">
      <Paper elevation={3} sx={authForm.paper}>
        <Typography component="h1" variant="h5">
          Sign in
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
            label="Password"
            type="password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
          />
          {error && (
            <Typography color="error" variant="body2" sx={authForm.errorText}>
              Username or password is incorrect
            </Typography>
          )}
          <Button
            type="submit"
            fullWidth
            variant="contained"
            sx={authForm.submitButton}
            disabled={isLoading}
          >
            {isLoading ? <CircularProgress size={24} /> : "Sign In"}
          </Button>
          <Button fullWidth variant="outlined" onClick={handleRegisterClick}>
            I don't have an account
          </Button>
        </Box>
      </Paper>
    </Container>
  );
};
