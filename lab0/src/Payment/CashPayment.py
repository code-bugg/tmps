from ..Interfaces.Payable import Payable


class CashPayment(Payable):  # cash can't be refunded remotely -> no Refundable
    def pay(self, amount: float) -> None:
        print(f"  Received {amount:.2f} in cash")