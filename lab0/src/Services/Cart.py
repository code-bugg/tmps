from ..Dataclasses.Item import Item


class Cart:
    """Only manages items and the raw total."""

    def __init__(self):
        self.items: list[Item] = []

    def add(self, item: Item) -> None:
        self.items.append(item)

    def total(self) -> float:
        return sum(i.price for i in self.items)