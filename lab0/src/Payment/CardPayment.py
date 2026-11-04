from ..Interfaces.Payable import Payable
from ..Interfaces.Refundable import Refundable


class CardPayment(Payable, Refundable):
    def pay(self, amount: float) -> None:
        print(f"  Charged {amount:.2f} to card")

    def refund(self, amount: float) -> None:
        print(f"  Refunded {amount:.2f} to card")