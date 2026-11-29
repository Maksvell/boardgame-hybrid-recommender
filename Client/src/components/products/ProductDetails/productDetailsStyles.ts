export const productDetails = {
  loadingContainer: {
    display: "flex",
    justifyContent: "center",
    alignItems: "center",
    height: "100vh",
  },
  container: {
    py: 4,
  },

  leftBox: {
    width: { xs: "100%", md: "50%" },
  },
  rightBox: {
    width: { xs: "100%", md: "50%" },
  },
  descriptionCard: {
    mb: 2,
    p: 2,
  },
};

export const productNotFound = {
  container: {
    maxWidth: "sm",
  },
  box: {
    display: "flex",
    flexDirection: "column",
    alignItems: "center",
    justifyContent: "center",
    minHeight: "60vh",
    textAlign: "center",
    gap: 3,
  },
};

export const productInformation = {
  headerStack: {
    alignItems: "center",
    justifyContent: "space-between",
    mb: 3,
  },
  mainStack: {
    mb: 3,
  },
  themesBox: {
    mb: 1,
  },
  themesStack: {
    flexWrap: "wrap",
    gap: 1,
  },
  actionButtons: {
    display: "flex",
    gap: 1,
  },
  stack: {
    alignItems: "center",
    spacing: 1,
  },
};

export const gameDetails = {
  card: {
    p: 2,
  },
  typeBox: {
    mb: 1,
  },
  typeStack: {
    flexWrap: "wrap",
    gap: 1,
  },
  stack: {
    alignItems: "center",
    mb: 1,
  },
};

export const gameFiles = {
  card: {
    mt: 2,
    p: 2,
  },
};

export const fullscreenPhotoDialog = {
  box: {
    position: "relative",
    bgcolor: "background.paper",
    p: 2,
  },
  closeButton: {
    position: "absolute",
    right: 8,
    top: 8,
    zIndex: 1,
  },
  imageContainer: {
    display: "flex",
    justifyContent: "center",
    alignItems: "center",
    position: "relative",
    minHeight: "80vh",
  },
  leftNavButton: {
    position: "absolute",
    left: 16,
  },
  rightNavButton: {
    position: "absolute",
    right: 16,
  },
  image: {
    maxWidth: "100%",
    maxHeight: "80vh",
    objectFit: "contain",
  },
};

export const productPhotoGallery = {
  mainContainer: {
    width: { xs: "100%", md: "100%" },
  },
  mainCard: {
    mb: 2,
  },
  mainImage: {
    height: 500,
    objectFit: "contain",
    cursor: "pointer",
    bgcolor: "background.default",
  },
  thumbnailContainer: {
    overflowX: "auto",
    pb: 1,
  },
  thumbnailCard: (isActive: boolean) => ({
    width: 80,
    height: 80,
    flexShrink: 0,
    cursor: "pointer",
    border: isActive ? 2 : 0,
    borderColor: "primary.main",
    transition: "all 0.2s ease-in-out",
    "&:hover": {
      transform: "scale(1.05)",
      boxShadow: 3,
    },
  }),
  thumbnailImage: {
    height: "100%",
    objectFit: "cover",
  },
};
