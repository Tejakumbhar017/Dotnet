
from playwright.sync_api import Page


class MyOrdersPage:

    def __init__(self, page: Page):
        self.page = page

        self.heading = page.get_by_role(
            "heading",
            name="My Orders"
        )

        self.continue_shopping_link = page.get_by_role(
            "link",
            name="Continue shopping"
        )

        self.details_links = page.get_by_role(
            "link",
            name="Details"
        )

    def open_my_orders_page(self, base_url):
        self.page.goto(f"{base_url}/orders")

    def continue_shopping(self):
        self.continue_shopping_link.click()

    def view_order_details(self, index=0):
        self.details_links.nth(index).click()
