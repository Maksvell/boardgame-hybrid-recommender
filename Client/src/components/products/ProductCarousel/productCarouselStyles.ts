export const productCarousel = {
  section: {
    mt: 4,
    mb: 2,
  },
  header: {
    display: "flex",
    justifyContent: "space-between",
    alignItems: "flex-end",
    mb: 1,
  },
  title: {
    fontWeight: "bold",
  },
  track: {
    display: "flex",
    gap: 2,
    overflowX: "auto",
    scrollSnapType: "x mandatory",
    // запас зверху й знизу, щоб збільшення картки при наведенні не обрізалося
    py: 1.5,
    px: 0.5,
    scrollbarWidth: "thin",
  },
  item: {
    flex: "0 0 auto",
    width: { xs: 220, sm: 240 },
    scrollSnapAlign: "start",
  },
};
