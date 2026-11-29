export const userOrders = {
  container: {
    py: 4,
  },
  title: {
    mb: 3,
  },
  loadingContainer: {
    display: "flex",
    height: "16rem",
    alignItems: "center",
    justifyContent: "center",
  },
  errorContainer: {
    mt: 4,
  },
};

export const emptyOrdersState = {
  paper: {
    p: 3,
  },
  text: {
    textAlign: "center",
    color: "text.secondary",
  },
};

export const orderAccordion = {
  accordion: {
    mb: 2,
  },
  summaryContainer: {
    display: "flex",
    width: "100%",
    alignItems: "center",
    justifyContent: "space-between",
  },
  titleSection: {
    display: "flex",
    alignItems: "center",
    gap: 2,
  },
  date: {
    color: "text.secondary",
  },
  detailsContainer: {
    display: "flex",
    flexDirection: "column",
    gap: 3,
  },
};

export const orderDetails = {
  container: {
    display: "grid",
    gridTemplateColumns: { xs: "1fr", sm: "1fr 1fr" },
    gap: 2,
  },
  label: {
    color: "text.secondary",
    mb: 0.5,
  },
};

export const orderActionButtons = {
  container: {
    display: "flex",
    gap: 2,
    mt: 3,
  },
};

export const orderItemsTable = {
  container: {
    mt: 2,
  },
};

export const checkoutResult = {
  paper: {
    p: 4,
    maxWidth: 400,
    mx: "auto",
    mt: 4,
    textAlign: "center",
  },
  icon: {
    fontSize: 64,
    mb: 2,
  },
  description: {
    mb: 3,
  },
  button: {
    mt: 2,
  },
  buttonContainer: {
    display: "flex",
    gap: 2,
    justifyContent: "center",
  },
  failedPaper: {
    p: 4,
    maxWidth: 600,
    mx: "auto",
    mt: 4,
    textAlign: "center",
  },
};
