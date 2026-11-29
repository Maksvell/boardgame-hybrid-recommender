import { SetProductOrder } from "./SetProductOrder";

export interface SetOrder{
    paymentType: number,
    deliveryType: number,
    elementsOfOrder: SetProductOrder[],
}