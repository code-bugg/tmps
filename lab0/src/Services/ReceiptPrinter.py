from .Cart import Cart


class ReceiptPrinter:
    """Only formats/prints receipts."""

    def print(self, cart: Cart, final_total: float) -> None:
        print("--- RECEIPT ---")
        for i in cart.items:
            print(f"  {i.name:<10} {i.price:>7.2f}")
        print(f"  {'TOTAL':<10} {final_total:>7.2f}")