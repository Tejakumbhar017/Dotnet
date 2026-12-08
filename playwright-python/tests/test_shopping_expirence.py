
import os
import re
from playwright.sync_api import Page, expect, TimeoutError
from pages.home_page import HomePage
from pages.login_page import LoginPage
from pages.Register_page import RegisterPage
from pages.customer_page import CustomerPage
from pages.product_page import ProductPage
from pages.shopping_cart_page import ShoppingCartPage
from pages.my_orders_page import MyOrdersPage


def test_complete_shopping_experience(page: Page, base_url):

    username = os.environ["PORTAL_USERNAME"]
    email = os.environ["PORTAL_EMAIL"]
    password = os.environ["PORTAL_PASSWORD"]

    # STEP 1: Home Page
    home = HomePage(page)
    home.open(base_url)

    expect(home.welcome_heading).to_be_visible()

    # STEP 2: Click Sign In
    home.click_sign_in()

    # STEP 3: Try Login first
    login = LoginPage(page)
    login.submit(username, password)

    try:
        page.wait_for_url(re.compile(r".*/DashBoard(?:/Index)?/?$", re.I),timeout=3000)

    except TimeoutError:

        # STEP 4: Login failed, so try Registration
        register = RegisterPage(page)
        register.open(base_url)

        expect(register.heading).to_be_visible()

        register.register(username,email,password,  password)

        # Registration should redirect to Login
        expect(page).to_have_url(re.compile(r".*/auth/?$", re.I),timeout=5000 )

        # STEP 5: Login after Registration
        login.open(base_url)
        login.submit(username, password)

        page.wait_for_url(re.compile(r".*/DashBoard(?:/Index)?/?$", re.I),timeout=5000)

    # STEP 6: Customer Search
    customer = CustomerPage(page)
    customer.open_customer_page(base_url)

    expect(customer.heading).to_be_visible()

    customer.search_customer("Anish")

    expect(customer.anish_customer).to_be_visible()

    customer.view_customer_record()

    expect(customer.customer_name).to_be_visible()

    # STEP 7: Products Page
    product = ProductPage(page)
    product.open_product_page(base_url)

    expect(product.heading).to_be_visible()

    # STEP 8: Add Product to Cart
    product.add_product_to_cart()

    # STEP 9: Shopping Cart
    cart = ShoppingCartPage(page)

    expect(cart.heading).to_be_visible()

    expect(cart.quantity_fields.first).to_be_visible()

    # Increase quantity to 2
    cart.update_quantity(2)

    expect(cart.quantity_fields.first).to_have_value("2")

    # STEP 10: Place Order
    expect(cart.place_order_button).to_be_visible()

    cart.place_order()

    # STEP 11: Order Confirmation
    expect(page).to_have_url(
        re.compile(r".*/orders/Details/\d+")
    )

    expect(
        page.get_by_text("was placed successfully.")
    ).to_be_visible()

    expect(
        page.get_by_role(
            "heading",
            name=re.compile(r"Order #\d+")
        )
    ).to_be_visible()

    # STEP 12: My Orders
    orders = MyOrdersPage(page)
    orders.open_my_orders_page(base_url)

    expect(orders.heading).to_be_visible()

    expect(orders.details_links.first).to_be_visible()

    orders.view_order_details()

    expect(
        page.get_by_role(
            "heading",
            name=re.compile(r"Order #\d+")
        )
    ).to_be_visible()

    expect(page.get_by_role("table")).to_be_visible()
