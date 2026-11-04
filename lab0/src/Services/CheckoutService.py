from ..Discount.Discount import Discount
from ..Interfaces.Payable import Payable
from .Cart import Cart
from .ReceiptPrinter import ReceiptPrinter


class CheckoutService:
    def __init__(self, discount: Discount, payment: Payable, printer: ReceiptPrinter):
        self.discount = discount
        self.payment = payment
        self.printer = printer

    def checkout(self, cart: Cart) -> float:
        final_total = self.discount.apply(cart.total())
        self.printer.print(cart, final_total)
        self.payment.pay(final_total)
        return final_total