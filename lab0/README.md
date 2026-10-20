# SOLID Shop

A tiny Python checkout system that demonstrates the five SOLID principles in a single, easy-to-read file.

## Requirements

- Python 3.9+
- No external dependencies

## Run

```bash
python3 solid_shop.py
```

Expected output:

```
Order 1: 10% off, paid by card
--- RECEIPT ---
  Keyboard     50.00
  Mouse        25.00
  TOTAL        67.50
  Charged 67.50 to card

Order 2: 20 off, paid in cash
--- RECEIPT ---
  Keyboard     50.00
  Mouse        25.00
  TOTAL        55.00
  Received 55.00 in cash

Order 3: no discount, card, then refund
--- RECEIPT ---
  Keyboard     50.00
  Mouse        25.00
  TOTAL        75.00
  Charged 75.00 to card
  Refunded 75.00 to card
```

## Structure

| Class | Role |
|---|---|
| `Item` | Plain data: a name and a price |
| `Cart` | Holds items and computes the raw total |
| `Discount` (abstract) | Interface for discount strategies |
| `NoDiscount`, `PercentDiscount`, `FixedDiscount` | Concrete discounts |
| `Payable` / `Refundable` (abstract) | Small payment interfaces |
| `CardPayment` | Implements both `Payable` and `Refundable` |
| `CashPayment` | Implements only `Payable` |
| `ReceiptPrinter` | Prints the receipt |
| `CheckoutService` | Coordinates discount, printing and payment |

## How each principle is applied

**S: Single Responsibility.** Every class has one reason to change. `Cart` manages items, `ReceiptPrinter` formats output, and `CheckoutService` only orchestrates the checkout.

**O: Open/Closed.** New discounts are added by creating a new `Discount` subclass. Existing code does not need to be edited.

**L: Liskov Substitution.** Any `Discount` can be used wherever a `Discount` is expected. `FixedDiscount` clamps the total at 0 so it honors the contract that a total is never negative.

**I: Interface Segregation.** Payment is split into `Payable` and `Refundable`, so `CashPayment` is not forced to implement a `refund()` method it cannot support.

**D: Dependency Inversion.** `CheckoutService` receives its discount, payment method and printer through its constructor and depends only on abstractions, never on concrete classes.

## Extending the project

Try these exercises. None of them should require changing `CheckoutService`:

1. Add `BuyOneGetOneDiscount(Discount)`.
2. Add `CryptoPayment(Payable)`.
3. Add `HtmlReceiptPrinter` with the same `print` method, and pass it into `CheckoutService`.

## Possible next steps

- Extract a `ReceiptPrinter` interface so printers are swappable by type.
- Add unit tests using fake payment and discount classes (easy thanks to dependency injection).
- Add a `Repository` interface to persist orders.
