export const header = {
  siteName: {
    flexGrow: 1,
    cursor: "pointer",
  },
  authButtons: {
    display: "flex",
    gap: 2,
  },
  userSection: {
    display: "flex",
    alignItems: "center",
    gap: 2,
  },
  avatar: {
    width: 32,
    height: 32,
  },
  menuIcon: {
    mr: 1,
    fontSize: 20,
  },
};

export const navigationPanel = {
  loadingContainer: {
    display: "flex",
    justifyContent: "center",
    p: 1,
  },
  navigationButton: {
    minHeight: "32px",
    height: "32px",
    py: 0,
    px: 1,
    fontSize: "0.875rem",
  },
  appBar: {
    borderBottom: 1,
    borderColor: "divider",
    height: "40px",
    minHeight: "40px",
    "& .MuiToolbar-root": {
      minHeight: "40px !important",
      height: "40px !important",
      padding: "0 !important",
    },
  },
  container: {
    height: "100%",
  },
  toolbar: {
    justifyContent: "center",
    gap: 1,
    overflowX: "auto",
    minHeight: 48,
    height: 48,
    p: 0,
  },
};

export const photoCard = {
  paper: (isMain: boolean) => ({
    position: "relative",
    borderRadius: 2,
    overflow: "hidden",
    border: isMain ? "3px solid primary.main" : "none",
    width: {
      xs: "calc(33.33% - 16px)",
      sm: "calc(25% - 16px)",
      md: "calc(16.66% - 16px)",
    },
  }),
  image: {
    width: "100%",
    height: "auto",
  },
  mainLabel: {
    position: "absolute",
    bottom: 0,
    left: 0,
    right: 0,
    textAlign: "center",
    bgcolor: "primary.main",
    color: "white",
  },
  menuButton: {
    position: "absolute",
    top: 5,
    right: 5,
    bgcolor: "rgba(255,255,255,0.7)",
  },
};

export const photoGrid = {
  container: {
    display: "flex",
    flexWrap: "wrap",
    gap: 2,
    justifyContent: "flex-start",
  },
};
