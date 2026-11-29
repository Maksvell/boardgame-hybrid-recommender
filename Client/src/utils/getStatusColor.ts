export const getStatusColor = (status: string) => {
  switch (status.toLowerCase()) {
    case "order placed":
      return "warning";
    case "order confirmed":
      return "info";
    case "order processing":
      return "primary";
    case "shipped":
      return "info";
    case "intransit":
      return "info";
    case "out for delivery":
      return "warning";
    case "delivered":
      return "success";
    default:
      return "default";
  }
};
