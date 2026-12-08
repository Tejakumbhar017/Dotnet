
from playwright.sync_api import Page


class HomePage:

    def __init__(self, page: Page):
        self.page = page

        self.home_link = page.get_by_role("link", name="Home")
        self.products_link = page.get_by_role("link", name="Products")
        self.customers_link = page.get_by_role("link", name="Customers")
        self.shopping_cart_link = page.get_by_role("link", name="Shopping Cart")
        self.my_orders_link = page.get_by_role("link", name="My Orders")
        self.sign_in_link = page.get_by_role("link", name="Sign in")
        self.register_link = page.get_by_role("link", name="Register")

        self.welcome_heading = page.get_by_role("heading", name="Welcome")

    def open(self, base_url):
        self.page.goto(base_url)

    def click_home(self):
        self.home_link.click()

    def click_products(self):
        self.products_link.click()

    def click_customers(self):
        self.customers_link.click()

    def click_shopping_cart(self):
        self.shopping_cart_link.click()

    def click_my_orders(self):
        self.my_orders_link.click()

    def click_sign_in(self):
        self.sign_in_link.click()

    def click_register(self):
        self.register_link.click()
