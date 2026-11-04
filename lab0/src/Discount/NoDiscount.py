from .Discount import Discount


class NoDiscount(Discount):
    def apply(self, total: float) -> float:
        return total