from .Dataclasses.Item import Item
from .Discount.FixedDiscount import FixedDiscount
from .Discount.NoDiscount import NoDiscount
from .Discount.PercentDiscount import PercentDiscount
from .Interfaces.Refundable import Refundable
from .Payment.CardPayment import CardPayment
from .Payment.CashPayment import CashPayment
from .Services.Cart import Cart
from .Services.CheckoutService import CheckoutService
from .Services.ReceiptPrinter import ReceiptPrinter


def main() -> None:
    cart = Cart()
    cart.add(Item("Keyboard", 50.0))
    cart.add(Item("Mouse", 25.0))

    print("Order 1: 10% off, paid by card")
    CheckoutService(PercentDiscount(10), CardPayment(), ReceiptPrinter()).checkout(cart)

    print("\nOrder 2: 20 off, paid in cash")
    CheckoutService(FixedDiscount(20), CashPayment(), ReceiptPrinter()).checkout(cart)

    print("\nOrder 3: no discount, card, then refund")
    card = CardPayment()
    total = CheckoutService(NoDiscount(), card, ReceiptPrinter()).checkout(cart)
    if isinstance(card, Refundable):
        card.refund(total)


if __name__ == "__main__":
    main()
