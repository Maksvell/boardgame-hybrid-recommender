export const productList = {
  loadingContainer: {
    display: "flex",
    justifyContent: "center",
    alignItems: "center",
    height: "100vh",
  },
};

export const addToCartButton = {
  container: {
    display: "flex",
    alignItems: "center",
    gap: 0.5,
  },
  quantityField: {
    width: 48,
    textAlign: "center",
  },
};

export const filterDrawer = {
  paper: {
    width: { xs: "100%", sm: 400 },
    p: 3,
  },
  header: {
    display: "flex",
    justifyContent: "space-between",
    alignItems: "center",
    mb: 3,
  },
  buttonsContainer: {
    display: "flex",
    gap: 2,
    mt: 2,
  },
};

export const productPagination = {
  container: {
    display: "flex",
    flexDirection: "column",
    alignItems: "center",
    gap: 2,
    mt: 4,
  },
  controls: {
    display: "flex",
    alignItems: "center",
    gap: 2,
  },
  pageSize: {
    minWidth: 120,
  },
};

export const productCard = {
  card: {
    maxWidth: 345,
    height: "100%",
    display: "flex",
    flexDirection: "column",
    transition: "transform 0.3s",
    "&:hover": {
      transform: "scale(1.05)",
      boxShadow: 3,
    },
  },
  mediaBox: {
    position: "relative",
  },
  cardMedia: {
    height: 200,
    objectFit: "cover",
  },
  ratingBadge: {
    position: "absolute",
    top: 10,
    right: 10,
    bgcolor: "rgba(255,255,255,0.8)",
    px: 1,
    py: 0.5,
    borderRadius: 3,
    display: "flex",
    alignItems: "center",
  },
  ratingIcon: {
    mr: 0.5,
    fontSize: 18,
  },
  content: {
    flexGrow: 1,
  },
  priceActionBox: {
    display: "flex",
    justifyContent: "space-between",
    alignItems: "center",
    mt: 1,
  },
  infoBox: {
    mt: 1,
    color: "text.secondary",
  },
};

export const productGrid = {
  errorText: {
    textAlign: "center",
    my: 8,
    color: "text.secondary",
  },
  container: {
    display: "flex",
    flexWrap: "wrap",
    justifyContent: "center",
    gap: 3,
  },
  itemBox: {
    width: {
      xs: "100%",
      sm: "calc(50% - 24px)",
      md: "calc(33.333% - 24px)",
    },
    flexGrow: 0,
  },
};

export const productListHeader = {
  container: {
    display: "flex",
    justifyContent: "space-between",
    alignItems: "center",
    mb: 4,
    flexDirection: { xs: "column", md: "row" },
    gap: 2,
  },
  title: {
    fontWeight: "bold",
  },
  controlsBox: {
    display: "flex",
    gap: 2,
    flexDirection: { xs: "column", sm: "row" },
    width: { xs: "100%", md: "auto" },
  },
  addButton: {
    width: { xs: "100%", sm: "auto" },
  },
  searchField: {
    width: 250,
  },
  orderSelect: {
    width: { xs: "100%", sm: 200 },
  },
  filterButton: {
    width: { xs: "100%", sm: "auto" },
  },
};

export const rangeFilter = {
  formControl: {},
  slider: {},
  labelsBox: {
    display: "flex",
    justifyContent: "space-between",
  },
};
