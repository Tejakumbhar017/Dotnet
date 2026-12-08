
from playwright.sync_api import Page, expect

from pages.shopping_cart_page import ShoppingCartPage


# Helper: Add a product before testing cart operations
def add_product_to_cart(page: Page, base_url):
    page.goto(f"{base_url}/products")

    page.get_by_role("button",name="Add to Cart").first.click()


# Test 1: Shopping Cart page should open
def test_shopping_cart_page_is_available(page: Page, base_url):
    cart = ShoppingCartPage(page)

    cart.open_shopping_cart_page(base_url)

    expect(cart.heading).to_be_visible()


# Test 2: Shopping Cart URL
def test_shopping_cart_page_url(page: Page, base_url):
    cart = ShoppingCartPage(page)

    cart.open_shopping_cart_page(base_url)

    expect(page).to_have_url(f"{base_url}/shopping-cart")


# # Test 3: Quantity field should be visible
# def test_quantity_field_is_visible(page: Page, base_url):
#     add_product_to_cart(page, base_url)

#     cart = ShoppingCartPage(page)

#     cart.open_shopping_cart_page(base_url)

#     expect(cart.quantity_fields.first).to_be_visible()


# Test 4: Update product quantity
def test_update_product_quantity(page: Page, base_url):
    add_product_to_cart(page, base_url)

    cart = ShoppingCartPage(page)

    cart.open_shopping_cart_page(base_url)

    cart.update_quantity(2)

    expect(cart.quantity_fields.first).to_have_value("2")


# Test 5: Remove product
def test_remove_product(page: Page, base_url):
    add_product_to_cart(page, base_url)

    cart = ShoppingCartPage(page)

    cart.open_shopping_cart_page(base_url)

    before_count = cart.remove_buttons.count()

    assert before_count > 0

    cart.remove_product()

    expect(cart.remove_buttons).to_have_count(
        before_count - 1
    )


# Test 6: Clear Cart button
def test_clear_cart_button(page: Page, base_url):
    add_product_to_cart(page, base_url)

    cart = ShoppingCartPage(page)

    cart.open_shopping_cart_page(base_url)

    expect(cart.clear_cart_button).to_be_visible()

    cart.clear_cart()

    expect(cart.remove_buttons).to_have_count(0)




# Test 8: My Orders navigation
def test_my_orders_navigation(page: Page, base_url):
    cart = ShoppingCartPage(page)

    cart.open_shopping_cart_page(base_url)

    expect(cart.my_orders_link).to_be_visible()

    cart.view_my_orders()

    expect(page).to_have_url(
        f"{base_url}/orders"
    )
