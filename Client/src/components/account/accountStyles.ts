export const authForm = {
  paper: {
    marginTop: 8,
    display: "flex",
    flexDirection: "column",
    alignItems: "center",
    padding: 3,
  },
  form: {
    width: "100%",
    mt: 1,
  },
  submitButton: {
    mt: 3,
    mb: 2,
  },
  secondaryButton: {
    mt: 1,
  },
  errorText: {
    textAlign: "center",
    mt: 2,
    mb: 2,
  },
};

export const accountProfile = {
  container: {
    mt: 4,
  },
  paper: {
    p: 4,
  },
  contentBox: {
    display: "flex",
    flexDirection: { xs: "column", md: "row" },
    gap: 3,
  },
  hideFileInput: {
    display: "none",
  },
};

export const profileHeader = {
  container: {
    display: "flex",
    justifyContent: "space-between",
    alignItems: "center",
    mb: 3,
  },
  buttonGroup: {
    display: "flex",
    gap: 1,
  },
};

export const userAvatar = {
  container: {
    width: { xs: "100%", md: "33.33%" },
    display: "flex",
    flexDirection: "column",
    alignItems: "center",
  },
  avatar: {
    width: 150,
    height: 150,
    mb: 2,
    bgcolor: "primary.main",
    fontSize: "4rem",
  },
};

export const profileForm = {
  container: {
    width: { xs: "100%", md: "66.66%" },
    display: "flex",
    flexDirection: "column",
    gap: 3,
  },
};

export const profileField = {
  text: {
    width: "100%",
    overflowWrap: "break-word",
    whiteSpace: "normal",
  },
};

export const photoGallery = {
  container: {
    mt: 4,
  },
  header: {
    display: "flex",
    justifyContent: "space-between",
    alignItems: "center",
    mb: 2,
  },
  errorText: {
    mb: 2,
  },
};

export const deleteAccountDialog = {
  errorText: {
    mt: 2,
  },
};
