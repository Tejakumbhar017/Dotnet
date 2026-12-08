
from playwright.sync_api import Page


class ShoppingCartPage:

    def __init__(self, page: Page):
        self.page = page

        self.main = page.get_by_role("main")

        self.heading = self.main.get_by_role(
            "heading",
            name="Shopping Cart"
        )

        self.quantity_fields = self.main.get_by_role(
            "spinbutton"
        )

        self.update_buttons = self.main.get_by_role(
            "button",
            name="Update"
        )

        self.remove_buttons = self.main.get_by_role(
            "button",
            name="Remove"
        )

        self.place_order_button = self.main.get_by_role(
            "button",
            name="Place Order"
        )

        self.clear_cart_button = self.main.get_by_role(
            "button",
            name="Clear Cart"
        )

        # My Orders is available in the navbar
        self.my_orders_link = page.get_by_role(
            "link",
            name="My Orders"
        ).first

    def open_shopping_cart_page(self, base_url):
        self.page.goto(f"{base_url}/shopping-cart")

    def update_quantity(self, quantity, index=0):
        self.quantity_fields.nth(index).fill(str(quantity))
        self.update_buttons.nth(index).click()

    def remove_product(self, index=0):
        self.remove_buttons.nth(index).click()

    def place_order(self):
        self.place_order_button.click()

    def clear_cart(self):
        self.clear_cart_button.click()

    def view_my_orders(self):
        self.my_orders_link.click()
