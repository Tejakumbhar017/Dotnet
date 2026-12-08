
from playwright.sync_api import Page, expect

from pages.customer_page import CustomerPage


def test_customer_search_and_view_details(page: Page, base_url):

    customer = CustomerPage(page)

    # Open Customers page
    customer.open_customer_page(base_url)

    expect(customer.heading).to_be_visible()

    # Search Anish only once
    customer.search_customer("Anish")

    expect(customer.anish_customer).to_be_visible()
    expect(customer.pranav_customer).to_have_count(0)

    # Open Anish details only once
    customer.view_customer_record()

    # Verify customer details
    expect(customer.customer_name).to_be_visible()
    expect(customer.company_name).to_be_visible()
    expect(customer.status).to_be_visible()
    expect(customer.email).to_be_visible()
    expect(customer.phone).to_be_visible()
    expect(customer.relationship_notes).to_be_visible()
