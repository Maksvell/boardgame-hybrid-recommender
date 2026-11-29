import { GetProductOrder } from "./GetProductOrder";

export interface GetOrder{
    id: number,
    userId: number,
    status: string,
    creationDate: string,
    estimatedDeliveryDate: string,
    paymentType: string,
    deliveryType: string,
    price: number,
    elementsOfOrder: GetProductOrder[],
}