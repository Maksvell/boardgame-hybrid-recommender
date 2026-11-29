import * as Yup from "yup";
import { GetProductType } from "../models/Product/ProductType/GetProductType";

export const productValidationSchema = Yup.object().shape({
  name: Yup.string()
    .required("Name is required")
    .min(4, "Name must be at least 4 characters")
    .max(50, "Name must not exceed 50 characters")
    .matches(
      /^[a-zA-Z0-9_\s]+$/,
      "Name can only contain letters, numbers, underscores, and spaces"
    ),

  price: Yup.number()
    .required("Price is required")
    .min(1, "Price must be at least 1"),

  amount: Yup.number()
    .required("Amount is required")
    .min(0, "Amount must be at least 0"),

  productTypeId: Yup.number()
    .required("Product Type is required")
    .min(1, "Product Type is invalid"),

  description: Yup.string()
    .optional()
    .max(1500, "Description must not exceed 1500 characters")
    .matches(
      /^[a-zA-Z0-9.,!?()'\-\s]*$/,
      "Description can only contain letters, numbers, and specific punctuation marks"
    ),

  publisher: Yup.string()
    .optional()
    .max(50, "Publisher must not exceed 50 characters")
    .matches(
      /^[a-zA-Z0-9.,!?'\-\s]*$/,
      "Publisher can only contain letters, numbers, and specific punctuation marks"
    ),

  themeIds: Yup.array()
    .of(Yup.number().min(1, "Theme ID must be at least 1"))
    .optional(),

  gameInfo: Yup.lazy((value) => {
    if (!value || Object.keys(value).length === 0) {
      return Yup.mixed().nullable();
    }

    return Yup.object().shape({
      minAmountOfPlayers: Yup.number()
        .required("Minimum number of players is required")
        .min(1, "Minimum number of players must be at least 1"),

      maxAmountOfPlayers: Yup.number()
        .required("Maximum number of players is required")
        .min(1, "Maximum number of players must be at least 1")
        .test(
          "max-players-greater-than-min",
          "Maximum players must not be less than minimum players",
          function (value) {
            const { minAmountOfPlayers } = this.parent;
            return !minAmountOfPlayers || value >= minAmountOfPlayers;
          }
        ),

      timeOfGame: Yup.string()
        .optional()
        .max(50, "Game time must not exceed 50 characters"),

      ageLimit: Yup.number()
        .required("Age limit is required")
        .min(1, "Age limit must be at least 1"),

      author: Yup.string()
        .optional()
        .max(50, "Author must not exceed 50 characters")
        .matches(
          /^[a-zA-Z0-9.,!?'\-\s]*$/,
          "Author can only contain letters, numbers, and specific punctuation marks"
        ),

      composition: Yup.string()
        .optional()
        .max(1500, "Composition must not exceed 1500 characters")
        .matches(
          /^[a-zA-Z0-9.,!?()'\-\s]*$/,
          "Composition can only contain letters, numbers, and specific punctuation marks"
        ),

      genreIds: Yup.array()
        .of(Yup.number().min(1, "Genre ID must be at least 1"))
        .optional(),

      categoryIds: Yup.array()
        .of(Yup.number().min(1, "Category ID must be at least 1"))
        .optional(),
    });
  }),
});

export const validateProductType = (
  productTypes: GetProductType[],
  productTypeId: number
): boolean => {
  const selectedType = productTypes.find((type) => type.id === productTypeId);
  return selectedType?.name === "Game";
};
