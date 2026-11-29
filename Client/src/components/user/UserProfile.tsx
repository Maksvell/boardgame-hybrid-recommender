import React, { useEffect, useState } from "react";
import {
  Container,
  Typography,
  Box,
  Paper,
  CircularProgress,
} from "@mui/material";
import { useParams } from "react-router-dom";
import { userService } from "../../services/userService";
import { UserInfo } from "../../models/Account/UserInfo";
import { UserInfoHeader } from "./UserProfile/UserInfoHeader";
import { UserAvatar } from "./UserProfile/UserAvatar";
import { UserDetails } from "./UserProfile/UserDetails";
import { UserPhotoGallery } from "./UserProfile/UserPhotoGallery";
import { getErrorMessage } from "../../utils/errorHandling";
import { accountProfile } from "../account/accountStyles";
import { userProfilePage } from "./userStyles";

export const UserProfile: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const [user, setUser] = useState<UserInfo | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  useEffect(() => {
    const fetchUser = async () => {
      try {
        const userData = await userService.getUser(Number(id));
        setUser(userData);
      } catch (err) {
        setError(getErrorMessage(err));
      } finally {
        setLoading(false);
      }
    };

    fetchUser();
  }, [id]);

  if (loading) {
    return (
      <Container maxWidth="md" sx={userProfilePage.loadingContainer}>
        <CircularProgress />
      </Container>
    );
  }

  if (error) {
    return (
      <Container maxWidth="md" sx={userProfilePage.errorContainer}>
        <Typography color="error" variant="h6">
          {error}
        </Typography>
      </Container>
    );
  }

  if (!user) {
    return (
      <Container maxWidth="md" sx={userProfilePage.container}>
        <Typography>User not found</Typography>
      </Container>
    );
  }

  return (
    <Container maxWidth="md" sx={userProfilePage.container}>
      <Paper elevation={3} sx={userProfilePage.paper}>
        <UserInfoHeader userName={user.userName} />

        <Box sx={accountProfile.contentBox}>
          <UserAvatar
            mainPhotoUrl={user.photos?.find((p) => p.isMain)?.url}
            userName={user.userName}
            email={user.email}
          />

          <UserDetails
            fullname={user.fullname || ""}
            description={user.description || ""}
            interests={user.interests || ""}
          />
        </Box>

        <UserPhotoGallery photos={user.photos || []} />
      </Paper>
    </Container>
  );
};
