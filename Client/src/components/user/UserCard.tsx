import { Card, CardContent, Box, Avatar, Typography } from "@mui/material";
import { useNavigate } from "react-router-dom";
import { User } from "../../models/Account/User";
import { userCard } from "./userStyles";

interface UserCardProps {
  user: User;
}

export const UserCard: React.FC<UserCardProps> = ({ user }) => {
  const navigate = useNavigate();
  return (
    <Card
      sx={userCard.card}
      onClick={() => {
        navigate(`/user/${user.id}`);
      }}
    >
      <CardContent sx={userCard.content}>
        <Box sx={userCard.userInfoBox}>
          <Avatar src={user.mainPhoto?.url} sx={userCard.avatar}>
            {user.userName?.[0].toUpperCase()}
          </Avatar>
          <Box>
            <Typography variant="h6" component="h2">
              {user.userName}
            </Typography>
            <Typography variant="body2" color="textSecondary">
              {user.email}
            </Typography>
          </Box>
        </Box>
      </CardContent>
    </Card>
  );
};
