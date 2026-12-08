
from playwright.sync_api import Page


class ProductPage:

    def __init__(self, page: Page):
        self.page = page

        self.heading = page.get_by_role(
            "heading",
            name="Products available for Sale"
        )

        self.product_names = page.locator(".card-title")

        self.details_buttons = page.get_by_role(
            "link",
            name="Details"
        )

        self.add_to_cart_buttons = page.get_by_role(
            "button",
            name="Add to Cart"
        )

        self.view_cart_buttons = page.get_by_role(
            "link",
            name="View Cart"
        )

        self.my_order_buttons = page.get_by_role(
            "link",
            name="My Orders"
        )

    def open_product_page(self, base_url):
        self.page.goto(f"{base_url}/products")

    def view_product_details(self, index=0):
        self.details_buttons.nth(index).click()

    def add_product_to_cart(self, index=0):
        self.add_to_cart_buttons.nth(index).click()

    def view_cart(self, index=0):
        self.view_cart_buttons.nth(index).click()

    def view_my_orders(self):
        self.my_order_buttons.first.click()
