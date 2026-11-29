import { Paper, Typography } from "@mui/material";
import { emptyOrdersState } from "./userOrdersStyles";

export const EmptyOrdersState = () => (
  <Paper sx={emptyOrdersState.paper}>
    <Typography variant="h6" sx={emptyOrdersState.text}>
      No orders found
    </Typography>
  </Paper>
);
