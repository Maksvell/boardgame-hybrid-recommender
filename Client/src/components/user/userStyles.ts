export const userListPage = {
  container: {
    py: 4,
  },
  headerBox: {
    mb: 4,
  },
  loadingBox: {
    display: "flex",
    justifyContent: "center",
    my: 4,
  },
  gridBox: {
    display: "grid",
    gridTemplateColumns: {
      xs: "1fr",
      sm: "repeat(2, 1fr)",
      md: "repeat(3, 1fr)",
    },
    gap: 3,
  },
  emptyBox: {
    textAlign: "center",
    my: 4,
  },
  paginationBox: {
    display: "flex",
    justifyContent: "center",
    mt: 4,
  },
  pageSizeBox: {
    width: { xs: "100%", sm: "200px" },
  },
};

export const userCard = {
  card: {
    height: "100%",
    display: "flex",
    flexDirection: "column",
  },
  content: {
    flexGrow: 1,
  },
  userInfoBox: {
    display: "flex",
    alignItems: "center",
    mb: 2,
  },
  avatar: {
    width: 64,
    height: 64,
    mr: 2,
  },
};

export const userProfilePage = {
  container: {
    mt: 4,
  },
  loadingContainer: {
    mt: 4,
    display: "flex",
    justifyContent: "center",
  },
  errorContainer: {
    mt: 4,
  },
  paper: {
    p: 4,
  },
};

export const adminUserListPage = {
  container: {
    py: 4,
  },
  headerBox: {
    mb: 4,
  },
  loadingBox: {
    display: "flex",
    justifyContent: "center",
    my: 4,
  },
  paginationBox: {
    display: "flex",
    justifyContent: "center",
    mt: 4,
  },
  pageSizeBox: {
    width: { xs: "100%", sm: "200px" },
  },
};

export const usersTable = {
  tableContainer: {},
  table: {
    minWidth: 650,
  },
  tableRow: {
    "&:last-child td, &:last-child th": {
      border: 0,
    },
  },
  avatar: {
    width: 40,
    height: 40,
  },
  rolesBox: {
    display: "flex",
    flexWrap: "wrap",
    gap: 0.5,
  },
  actionsBox: {
    display: "flex",
    justifyContent: "center",
  },
  noUsersBox: {
    textAlign: "center",
    my: 4,
  },
};

export const userSearchBar = {
  searchField: {
    mb: 2,
  },
  searchIcon: {
    mr: 1,
    color: "action.active",
  },
};

export const roleEditDialog = {
  rolesContainer: {
    mt: 2,
    mb: 1,
  },
  roleChipsBox: {
    display: "flex",
    flexWrap: "wrap",
    gap: 0.5,
    mb: 2,
  },
  formControl: {
    mt: 2,
  },
  noteText: {
    display: "block",
    mt: 1,
  },
};
