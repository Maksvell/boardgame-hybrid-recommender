import { AccountPhoto } from "../Account/AccountPhoto";
import { ReviewPhoto } from "./ReviewPhoto";

export interface Review {
  id: number;
  userId: number;
  productId: number;
  text: string;
  rating: number;
  numOfPositiveReactions: number;
  numOfNegativeReactions: number;
  currentUserReaction: boolean | null;
  date: string;
  photos: ReviewPhoto[];
  username: string;
  userPhoto: AccountPhoto;
}
