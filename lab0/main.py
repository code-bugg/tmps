"""
Mini project: tiny shop checkout demonstrating SOLID.

S - Single Responsibility : each class has one reason to change
O - Open/Closed           : add new discounts without editing existing code
L - Liskov Substitution   : any Discount / Payment can replace its base type
I - Interface Segregation : small interfaces (Payable, Refundable)
D - Dependency Inversion  : CheckoutService depends on abstractions
"""
from abc import ABC, abstractmethod
from dataclasses import dataclass


# ---------- Data (S: only holds data) ----------
@dataclass
class Item:
    name: str
    price: float


# ---------- O + L: Discounts ----------
class Discount(ABC):
    @abstractmethod
    def apply(self, total: float) -> float:
        """Return the new total (never negative)."""


class NoDiscount(Discount):
    def apply(self, total: float) -> float:
        return total


class PercentDiscount(Discount):
    def __init__(self, percent: float):
        self.percent = percent

    def apply(self, total: float) -> float:
        return total * (1 - self.percent / 100)


class FixedDiscount(Discount):
    def __init__(self, amount: float):
        self.amount = amount

    def apply(self, total: float) -> float:
        return max(0.0, total - self.amount)  # keeps the contract: never negative


# To add "BlackFridayDiscount", just create a new class. Nothing else changes (O).


# ---------- I: small, separate interfaces ----------
class Payable(ABC):
    @abstractmethod
    def pay(self, amount: float) -> None: ...


class Refundable(ABC):
    @abstractmethod
    def refund(self, amount: float) -> None: ...


class CardPayment(Payable, Refundable):
    def pay(self, amount: float) -> None:
        print(f"  Charged {amount:.2f} to card")

    def refund(self, amount: float) -> None:
        print(f"  Refunded {amount:.2f} to card")


class CashPayment(Payable):  # cash can't be refunded remotely -> no Refundable
    def pay(self, amount: float) -> None:
        print(f"  Received {amount:.2f} in cash")


# ---------- S: separate responsibilities ----------
class Cart:
    """Only manages items and the raw total."""

    def __init__(self):
        self.items: list[Item] = []

    def add(self, item: Item) -> None:
        self.items.append(item)

    def total(self) -> float:
        return sum(i.price for i in self.items)


class ReceiptPrinter:
    """Only formats/prints receipts."""

    def print(self, cart: Cart, final_total: float) -> None:
        print("--- RECEIPT ---")
        for i in cart.items:
            print(f"  {i.name:<10} {i.price:>7.2f}")
        print(f"  {'TOTAL':<10} {final_total:>7.2f}")


# ---------- D: depends on abstractions, not concrete classes ----------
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


# ---------- Demo ----------
if __name__ == "__main__":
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
