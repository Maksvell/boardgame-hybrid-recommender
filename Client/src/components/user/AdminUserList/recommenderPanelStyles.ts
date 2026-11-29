export const recommenderPanel = {
  paper: {
    p: 3,
    mb: 4,
  },
  header: {
    display: "flex",
    alignItems: { xs: "flex-start", sm: "center" },
    justifyContent: "space-between",
    flexDirection: { xs: "column", sm: "row" },
    gap: 2,
    mb: 2,
  },
  stats: {
    display: "grid",
    gridTemplateColumns: { xs: "repeat(2, 1fr)", md: "repeat(4, 1fr)" },
    gap: 2,
  },
  statLabel: {
    color: "text.secondary",
  },
  chips: {
    display: "flex",
    flexWrap: "wrap",
    gap: 1,
    mt: 2,
  },
  alert: {
    mt: 2,
  },
};
