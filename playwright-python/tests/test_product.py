
import re

from playwright.sync_api import Page, expect

from pages.product_page import ProductPage


# Test 1: Product page should open
def test_product_page_is_available(page: Page, base_url):
    product = ProductPage(page)

    product.open_product_page(base_url)

    expect(product.heading).to_be_visible()


# Test 2: Product page URL
def test_product_page_url(page: Page, base_url):
    product = ProductPage(page)

    product.open_product_page(base_url)

    expect(page).to_have_url(f"{base_url}/products")


# Test 3: Product names should be displayed
def test_product_names_are_displayed(page: Page, base_url):
    product = ProductPage(page)

    product.open_product_page(base_url)

    expect(product.product_names.first).to_be_visible()

    assert product.product_names.count() > 0


# Test 4: Product Details button
def test_product_details_button(page: Page, base_url):
    product = ProductPage(page)

    product.open_product_page(base_url)

    expect(product.details_buttons.first).to_be_visible()

    product.view_product_details()

    expect(page).to_have_url(
        re.compile(r".*/products/Details/\d+")
    )


# Test 5: Add to Cart button
def test_add_to_cart_buttons(page: Page, base_url):
    product = ProductPage(page)

    product.open_product_page(base_url)

    expect(product.add_to_cart_buttons.first).to_be_visible()

    product.add_product_to_cart()

    expect(page).to_have_url(
        f"{base_url}/shopping-cart"
    )


# Test 6: View Cart button
def test_view_cart_button(page: Page, base_url):
    product = ProductPage(page)

    product.open_product_page(base_url)

    expect(product.view_cart_buttons.first).to_be_visible()

    product.view_cart()

    expect(page).to_have_url(
        f"{base_url}/shopping-cart"
    )


# Test 7: My Orders button
def test_my_orders_button(page: Page, base_url):
    product = ProductPage(page)

    product.open_product_page(base_url)

    expect(product.my_order_buttons.first).to_be_visible()

    product.view_my_orders()

    expect(page).to_have_url(
        f"{base_url}/orders"
    )


# # Test 8: Multiple products should be displayed
# def test_multiple_products_are_displayed(page: Page, base_url):
#     product = ProductPage(page)

#     product.open_product_page(base_url)

#     assert product.add_to_cart_buttons.count() >= 2

#     assert product.details_buttons.count() >= 2
