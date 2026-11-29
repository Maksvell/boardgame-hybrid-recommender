import React from "react";
import { Box, Typography, Button, Container } from "@mui/material";
import { Link } from "react-router-dom";
import { productNotFound } from "./productDetailsStyles";

export const ProductNotFound: React.FC = () => (
  <Container maxWidth="sm">
    <Box sx={productNotFound.box}>
      <Typography variant="h4" component="h1" gutterBottom>
        Product Not Found
      </Typography>
      <Typography variant="body1" color="text.secondary" paragraph>
        Sorry, we couldn't find the product you're looking for. It may have been
        removed or is no longer available.
      </Typography>
      <Button
        component={Link}
        to="/products"
        variant="contained"
        color="primary"
        size="large"
      >
        Browse Products
      </Button>
    </Box>
  </Container>
);
