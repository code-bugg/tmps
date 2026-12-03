# Laboratory Work No. 3 — Behavioral Design Patterns

## 1. Domain description

A small coffee-shop ordering system. A customer builds an **order** from coffees (an espresso or a latte, optionally
with milk and vanilla syrup), pays for it, and the shop prepares it until the customer collects it.
An order is a long-lived object with a lifecycle (`Draft → Paid → Preparing → Ready → Collected`, or `Draft → Cancelled`).
Everything the user does is a **command**, the lifecycle rules live in **state** classes, and the parts of the shop that
care about progress (barista screen, customer notifications, accounting) are **observers**.

Patterns implemented: **State**, **Command**, **Observer**. They share one execution path:

```
user input → IOrderCommand → Order → current IOrderState → transition → IOrderObserver(s)
```

Reused from Lab 2: **Factory** (`ICoffeeFactory` creates the base drink), **Decorator** (milk / vanilla wrap it, so an
order item is a decorator chain), **Adapter** (`IPaymentProcessor`, used by `PayOrderCommand` and `DraftState`).

---

## 2. Patterns

### 2.1 State

**Why here:** the rules "what may happen to an order" depend entirely on where the order is in its lifecycle
(items can only change while it is a draft, you cannot pay twice, a collected order accepts nothing).
Without State these rules become a growing `switch` on a status field inside `Order`.

**Class diagram**

```mermaid
classDiagram
    class Order {
        <<Context>>
        -IOrderState _state
        +State IOrderState
        +AddItem(ICoffee coffee)
        +RemoveItem(ICoffee coffee)
        +PayAsync(IPaymentProcessor processor, string currency) Task
        +Advance()
        +Cancel()
        ~TransitionTo(IOrderState next)
    }
    class IOrderState {
        <<interface>>
        +Name string
        +AddItem(Order order, ICoffee coffee)
        +RemoveItem(Order order, ICoffee coffee)
        +PayAsync(Order order, IPaymentProcessor processor, string currency, CancellationToken ct) Task
        +Advance(Order order)
        +Cancel(Order order)
    }
    class OrderState {
        <<abstract>>
        every operation forbidden by default
    }
    class DraftState
    class PaidState
    class PreparingState
    class ReadyState
    class CollectedState
    class CancelledState

    Order o-- IOrderState : current state
    IOrderState <|.. OrderState
    OrderState <|-- DraftState
    OrderState <|-- PaidState
    OrderState <|-- PreparingState
    OrderState <|-- ReadyState
    OrderState <|-- CollectedState
    OrderState <|-- CancelledState
    DraftState ..> PaidState : Pay
    DraftState ..> CancelledState : Cancel
    PaidState ..> PreparingState : Advance
    PreparingState ..> ReadyState : Advance
    ReadyState ..> CollectedState : Advance
```

**Code snippet** — [`DraftState.cs`](src/CoffeeShop/Behavioral/State/DraftState.cs): the only state that accepts payment;
it decides whether the transition happens.

```csharp
    public override async Task PayAsync(
        Order order,
        IPaymentProcessor processor,
        string currency,
        CancellationToken cancellationToken)
    {
        if (order.Items.Count == 0)
        {
            throw new OrderOperationException("Cannot pay for an empty order.");
        }

        // IPaymentProcessor is the Adapter target from Lab 2: the state does not know about HTTP.
        var payment = await processor.ChargeAsync(order.Total, currency, cancellationToken);

        if (!payment.IsSuccessful)
        {
            // The order stays Draft, so the customer can retry or cancel.
            throw new OrderOperationException($"Payment declined: {payment.Message}");
        }

        order.RecordPayment(payment);
        order.TransitionTo(new PaidState());
    }

    public override void Cancel(Order order) => order.TransitionTo(new CancelledState());
```

`Order` never checks what is allowed; it forwards the call to `_state`, and the state either performs the transition
(`order.TransitionTo(new PaidState())`) or throws. A declined payment leaves the order in `DraftState`.

**Unit tests** — [`StateTests.cs`](tests/CoffeeShop.Tests/Behavioral/StateTests.cs)

| Test | What it checks |
|---|---|
| `Order_WalksThroughTheWholeLifecycle_WhenEveryTransitionIsValid` | Draft → Paid → Preparing → Ready → Collected, each step lands in the expected state class |
| `ForbiddenOperations_AreRejected_AndLeaveTheStateUnchanged` | Advance on Draft, AddItem/Cancel/Pay on Paid throw and the state does not change; the gateway is never called |
| `TerminalStates_RejectEveryOperation` | Cancelled and Collected reject all five operations |
| `DeclinedPayment_KeepsOrderDraft_AndAllowsARetry` | a declined charge keeps the order Draft; a later approved charge moves it to Paid |
| `PayingAnEmptyOrder_IsRejected_BeforeAnyCharge` | the guard runs before the payment processor is touched |

---

### 2.2 Command

**Why here:** user actions (add a coffee, pay, advance, cancel) must be logged, and adding a coffee must be undoable.
Making each action an object lets one invoker (`CommandHistory`) log and undo any of them without knowing what they do.
The business rules stay in the receiver (`Order` and its states), not in the commands.

**Class diagram**

```mermaid
classDiagram
    class IOrderCommand {
        <<interface>>
        +Description string
        +CanUndo bool
        +ExecuteAsync(CancellationToken ct) Task
        +Undo()
    }
    class AddItemCommand {
        -Order order
        -ICoffee coffee
    }
    class PayOrderCommand {
        -Order order
        -IPaymentProcessor processor
    }
    class AdvanceOrderCommand
    class CancelOrderCommand
    class CommandHistory {
        <<Invoker>>
        -Stack~IOrderCommand~ _undoStack
        -List~string~ _log
        +Log IReadOnlyList~string~
        +CanUndo bool
        +ExecuteAsync(IOrderCommand command) Task
        +Undo() string
    }
    class Order {
        <<Receiver>>
    }
    class IPaymentProcessor {
        <<interface>>
    }

    IOrderCommand <|.. AddItemCommand
    IOrderCommand <|.. PayOrderCommand
    IOrderCommand <|.. AdvanceOrderCommand
    IOrderCommand <|.. CancelOrderCommand
    CommandHistory o-- IOrderCommand : undo stack
    AddItemCommand --> Order : receiver
    PayOrderCommand --> Order : receiver
    PayOrderCommand --> IPaymentProcessor
    AdvanceOrderCommand --> Order : receiver
    CancelOrderCommand --> Order : receiver
```

**Code snippet** — [`CommandHistory.cs`](src/CoffeeShop/Behavioral/Command/CommandHistory.cs): the invoker.

```csharp
    public async Task ExecuteAsync(IOrderCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        // If this throws (forbidden transition, declined payment...) nothing below runs:
        // a failed command is neither logged as done nor offered for undo.
        await command.ExecuteAsync(cancellationToken);
        _log.Add($"DO   {command.Description}");

        if (command.CanUndo)
        {
            _undoStack.Push(command);
        }
        else
        {
            // An irreversible step happened. Older commands may no longer be valid to undo
            // (you cannot remove an item from an order that is already paid), so forget them.
            _undoStack.Clear();
        }
    }
```

The history only sees `IOrderCommand`. A command that throws is neither logged nor pushed, and an irreversible command
(`CanUndo == false`, e.g. payment) clears the undo stack because older "add item" commands are no longer valid to undo.

**Unit tests** — [`CommandTests.cs`](tests/CoffeeShop.Tests/Behavioral/CommandTests.cs)

| Test | What it checks |
|---|---|
| `ExecutingThenUndoingAddItem_RestoresTheOriginalState` | execute then undo gives back an empty order with total 0 |
| `Undo_ReversesCommandsInLastInFirstOutOrder` | two adds are undone newest-first |
| `PayOrderCommand_IsNotUndoable_AndClearsTheUndoStack` | payment has `CanUndo == false`, empties the undo stack, `Undo` throws |
| `FailedCommand_IsNotLogged_AndDoesNotDisturbTheUndoStack` | a rejected command leaves log and undo stack untouched |
| `History_LogsExecutedAndUndoneCommandsInOrder` | the audit log contains `DO` and `UNDO` lines in order |

---

### 2.3 Observer

**Why here:** several independent parts of the shop must react when an order changes state (kitchen screen,
customer message, accounting) and the set of listeners changes at runtime (the user can switch them on and off).
`Order` must not know any of them.

**Class diagram**

```mermaid
classDiagram
    class IOrderSubject {
        <<interface>>
        +Attach(IOrderObserver observer)
        +Detach(IOrderObserver observer) bool
    }
    class IOrderObserver {
        <<interface>>
        +OnOrderStateChanged(OrderStateChanged change)
    }
    class Order {
        <<Subject>>
        -List~IOrderObserver~ _observers
        -Notify(OrderStateChanged change)
    }
    class OrderStateChanged {
        <<immutable event>>
        +OrderId int
        +From string
        +To string
        +Total decimal
        +ItemNames IReadOnlyList~string~
    }
    class BaristaDisplayObserver
    class CustomerNotifierObserver
    class SalesLedgerObserver {
        +TotalRevenue decimal
        +PaidOrders int
    }

    IOrderSubject <|.. Order
    Order o-- IOrderObserver : observers
    IOrderObserver <|.. BaristaDisplayObserver
    IOrderObserver <|.. CustomerNotifierObserver
    IOrderObserver <|.. SalesLedgerObserver
    Order ..> OrderStateChanged : publishes
    IOrderObserver ..> OrderStateChanged : receives
```

**Code snippet** — [`Order.cs`](src/CoffeeShop/Domain/Order.cs): the subject's transition and notify loop.

```csharp
    internal void TransitionTo(IOrderState next)
    {
        var change = new OrderStateChanged(
            Id,
            _state.Name,
            next.Name,
            Total,
            _items.Select(item => item.Name).ToList());

        _state = next;
        Notify(change);
    }

    private void Notify(OrderStateChanged change)
    {
        // Iterate over a copy so an observer may unsubscribe itself while being notified.
        foreach (var observer in _observers.ToArray())
        {
            observer.OnOrderStateChanged(change);
        }
    }
```

`Order` talks only to `IOrderObserver`. The event is an immutable snapshot without a reference to the order, so an observer
cannot call back and cause an update loop, and iterating over a copy lets an observer unsubscribe while being notified.

**Unit tests** — [`ObserverTests.cs`](tests/CoffeeShop.Tests/Behavioral/ObserverTests.cs)

| Test | What it checks |
|---|---|
| `AllSubscribedObservers_AreNotified_WithTheTransitionDetails` | every subscriber gets one event with the right id, from/to, total and items |
| `UnsubscribedObserver_IsNoLongerNotified` | after `Detach` the observer receives nothing; detaching twice returns false |
| `AttachingTheSameObserverTwice_NotifiesItOnlyOnce` | duplicate subscription does not duplicate notifications |
| `ObserverCanUnsubscribeItself_WhileBeingNotified_WithoutSkippingOthers` | safe modification during notification |
| `SalesLedger_CountsRevenueOnlyForOrdersThatBecomePaid` | the ledger counts the Paid transition once and ignores other transitions |

---

### 2.4 How the patterns interact

The execution path `Command → State → Observer` is covered end to end in
[`PatternInteractionTests.cs`](tests/CoffeeShop.Tests/Behavioral/PatternInteractionTests.cs):

| Test | What it checks |
|---|---|
| `PayCommand_ChangesState_ChargesTheDecoratedPrice_AndNotifiesObservers` | a `PayOrderCommand` moves the order to Paid, charges 5.25 (Factory + two Decorators), and the observer receives Draft → Paid |
| `DeclinedPayment_FailsTheCommand_AndNobodyIsNotified` | a declined payment changes nothing and notifies nobody |
| `Console_TogglingAnObserverAtRuntime_ChangesWhatTheUserSees` | behavior changes at runtime: the barista screen shows the ticket, is switched off, and then stays silent |
| `Console_ReportsForbiddenActions_InsteadOfCrashing` | a forbidden transition is reported to the user |
| `CoffeeBuilder_RejectsUnknownAddons` | Lab 2 reuse: unknown add-ons are rejected |

**Test run:** run `dotnet test` and paste a screenshot here:

> _screenshot of the passing `dotnet test` run_

---

## 3. Conclusions

- **State was the pattern that touched the most code.** Every operation is on the interface, so adding an operation means touching
  the interface and the base class, and adding a state that sits *between* two existing ones means editing the
  predecessor's transition line. A base class that forbids everything by default keeps those edits small.
  A table-driven transition map would have been more open for extension but harder to read.
- **Undo is easy for "add item" and meaningless for "pay".** Undoing a payment would need a refund operation that the
  Lab 2 `IPaymentProcessor` does not have. I made undo explicit with `CanUndo` and let irreversible commands clear the undo stack, which keeps the history honest.
- **Observers can easily create loops or crashes.** Publishing an immutable event without a reference to the order, and iterating
  over a copy of the observer list, removed both problems.
- **What I would design differently:** a notification currently exists only for state changes, not for item changes;
  observer exceptions are not isolated (one failing observer stops the others); and state names are plain strings shared through
  `OrderStatus`, which is simple but not type-safe.
