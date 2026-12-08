
import re

from playwright.sync_api import Page, expect

from pages.my_orders_page import MyOrdersPage


# Test 1: My Orders page should open
def test_my_orders_page_is_available(page: Page, base_url):
    orders = MyOrdersPage(page)

    orders.open_my_orders_page(base_url)

    expect(orders.heading).to_be_visible()


# Test 2: My Orders page URL
def test_my_orders_page_url(page: Page, base_url):
    orders = MyOrdersPage(page)

    orders.open_my_orders_page(base_url)

    expect(page).to_have_url( f"{base_url}/orders")


# # Test 3: Order Details links should be displayed
# def test_order_details_links_are_visible(page: Page, base_url):
#     orders = MyOrdersPage(page)

#     orders.open_my_orders_page(base_url)

#     expect(orders.details_links.first).to_be_visible()

#     assert orders.details_links.count() > 0


# Test 4: Click Order Details
def test_view_order_details(page: Page, base_url):
    orders = MyOrdersPage(page)

    orders.open_my_orders_page(base_url)

    expect(orders.details_links.first).to_be_visible()

    orders.view_order_details()

    expect(page).to_have_url(
        re.compile(r".*/orders/Details/\d+")
    )


# Test 5: Order information should be displayed
def test_order_information(page: Page, base_url):
    orders = MyOrdersPage(page)

    orders.open_my_orders_page(base_url)

    orders.view_order_details()

    expect(
        page.get_by_role(
            "heading",
            name=re.compile(r"Order #\d+"))).to_be_visible()

    expect(page.get_by_role("table") ).to_be_visible()
    expect(page.get_by_text("Order total") ).to_be_visible()


# Test 6: Continue Shopping link
def test_continue_shopping(page: Page, base_url):
    orders = MyOrdersPage(page)

    orders.open_my_orders_page(base_url)

    expect(orders.continue_shopping_link).to_be_visible()

    orders.continue_shopping()

    expect(page).to_have_url(
        re.compile(r".*/products/?$")
    )
