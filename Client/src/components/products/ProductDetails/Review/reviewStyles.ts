export const reviewsSection = {
  container: {
    mt: 4,
    p: 2,
  },
  title: {
    mb: 3,
  },
  noReviewsText: {
    textAlign: "center",
    my: 1,
    color: "text.secondary",
  },
  loadingContainer: {
    display: "flex",
    justifyContent: "center",
    p: 3,
  },
};

export const addReviewForm = {
  container: {
    mt: 2,
  },
  textField: {
    rows: 4,
    variant: "outlined",
    sx: { mt: 2 },
  },
  existingPhotosContainer: {
    mt: 2,
  },
  photoUploadButton: {
    variant: "outlined",
    sx: { mt: 2 },
  },
  fileList: {
    sx: { mt: 1 },
  },
  closeButton: {
    position: "absolute",
    right: 4,
    top: 4,
    bgcolor: "rgba(255, 255, 255, 0.8)",
  },
  fileItem: {
    position: "relative",
    p: 1,
    border: "1px solid",
    borderColor: "divider",
    borderRadius: 1,
    display: "flex",
    alignItems: "center",
  },
  fileNameText: {
    variant: "caption",
    sx: {
      maxWidth: 150,
      overflow: "hidden",
      textOverflow: "ellipsis",
      whiteSpace: "nowrap",
    },
  },
  actionButtons: {
    mt: 2,
  },
};

export const quickRatingSection = {
  container: {
    mb: 3,
  },
  writeReviewButton: {
    variant: "contained",
    sx: { mt: 2 },
  },
};

export const reviewList = {
  controlsContainer: {
    display: "flex",
    gap: 2,
    mb: 2,
    mt: 2,
  },
  select: {
    size: "small",
    sx: { minWidth: 120 },
  },
  reviewCard: {
    mb: 2,
  },
  reviewHeader: {
    display: "flex",
    alignItems: "center",
    mb: 2,
  },
  userAvatar: {
    width: 32,
    height: 32,
    mr: 1,
  },
  userInfoContainer: {
    flex: 1,
  },
  reviewPhotos: {
    sx: { mt: 2 },
    cols: 3,
    rowHeight: 164,
  },
  reactioBox: {
    display: "flex",
    alignItems: "center",
    gap: 2,
  },
  paginationContainer: {
    display: "flex",
    justifyContent: "center",
    mt: 2,
  },
};

export const reviewReactions = {
  container: {
    display: "flex",
    alignItems: "center",
    gap: 1,
    mt: 1,
  },
};

export const userReviewCard = {
  container: {
    mb: 3,
  },
  card: {
    p: 2,
    mb: 2,
  },
  headerContainer: {
    display: "flex",
    alignItems: "center",
    mb: 2,
  },
  avatar: {
    width: 32,
    height: 32,
    mr: 1,
  },
  reviewPhotos: {
    sx: { mt: 2 },
    cols: 3,
    rowHeight: 164,
  },
  actionsContainer: {
    display: "flex",
    alignItems: "center",
    mt: 2,
  },
  actionButtons: {
    ml: "auto",
    display: "flex",
    gap: 1,
  },
};

export const userReviewPreview = {
  container: {
    mb: 3,
  },
  updateButton: {
    variant: "contained",
    sx: { mt: 2 },
  },
};
