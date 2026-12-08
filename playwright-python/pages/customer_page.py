
from playwright.sync_api import Page


class CustomerPage:

    def __init__(self, page: Page):
        self.page = page

        # Customer list
        self.heading = page.get_by_role(
            "heading",
            name="Customer CRM"
        )

        self.search_box = page.get_by_placeholder(
            "Search name, company, or email"
        )

        self.search_button = page.get_by_role(
            "button",
            name="Search"
        )

        self.anish_customer = page.get_by_text(
            "Anish Adak",
            exact=True
        )

        self.pranav_customer = page.get_by_text(
            "Pranav Waghmode",
            exact=True
        )

        # View Record link or button
        self.view_record_button = page.locator(
            "a, button"
        ).filter(
            has_text="View Record"
        ).first

        # Customer details
        self.customer_name = page.get_by_role(
            "heading",
            name="Anish Adak"
        )

        self.company_name = page.get_by_text(
            "Northwind Traders",
            exact=True
        )

        self.status = page.get_by_text(
            "Active",
            exact=True
        )

        self.email = page.get_by_role(
            "link",
            name="anish.adak@example.com"
        )

        self.phone = page.get_by_text(
            "555-0101",
            exact=True
        )

        self.relationship_notes = page.get_by_text(
            "Interested in the spring product range.",
            exact=True
        )

        self.back_to_customers_link = page.get_by_role(
            "link",
            name="Back to Customers"
        )

    # Open customer page
    def open_customer_page(self, base_url):
        self.page.goto(f"{base_url}/customers")

    # Search customer
    def search_customer(self, name):
        self.search_box.fill(name)
        self.search_button.click()

    # Click View Record automatically
    def view_customer_record(self):
        self.view_record_button.wait_for(
            state="visible",
            timeout=10000
        )

        self.view_record_button.click()

    # Back to Customers
    def back_to_customers(self):
        self.back_to_customers_link.click()
