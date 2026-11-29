export const cart = {
  container: {
    py: 4,
  },
  paper: {
    p: 3,
    mb: 3,
  },
};

export const cartEmpty = {
  paper: {
    p: 4,
    textAlign: "center",
  },
  button: {
    mt: 2,
  },
};

export const cartItem = {
  container: {
    mb: 2,
  },
  itemBox: {
    display: "flex",
    alignItems: "center",
    justifyContent: "space-between",
    gap: 2,
  },
  productLink: {
    textDecoration: "none",
    color: "inherit",
    display: "block",
    "&:hover": {
      textDecoration: "underline",
    },
  },
  priceBox: {
    flex: 3,
  },
  quantityBox: {
    flex: 3,
    display: "flex",
    alignItems: "center",
  },
  quantityField: {
    width: 60,
    mx: 1,
  },
  actionsBox: {
    flex: 2,
    display: "flex",
    justifyContent: "flex-end",
  },
  divider: {
    my: 2,
  },
};

export const paymentSection = {
  container: {
    mt: 3,
  },
  formControl: {
    mb: 2,
  },
  totalBox: {
    display: "flex",
    justifyContent: "space-between",
    mt: 3,
  },
  actionsBox: {
    display: "flex",
    justifyContent: "flex-end",
    mt: 3,
  },
};
