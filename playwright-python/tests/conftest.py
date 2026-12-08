
import os
import pytest


@pytest.fixture(scope="session")
def base_url() -> str:

    value = os.environ.get("BASE_URL")

    if not value:
        pytest.fail("Set BASE_URL to the test application's URL")

    return value.rstrip("/")


# Browser visible with 1 second delay
@pytest.fixture(scope="session")
def browser_type_launch_args():

    return {
        "headless": False,
        "slow_mo": 1000
    }


# Test execution order
def pytest_collection_modifyitems(items):

    file_order = {
        "test_home.py": 1,
        "test_login.py": 2,
        "test_register.py": 3,
        "test_customers.py": 4,
        "test_product.py": 5,
        "test_shopping_cart.py": 6,
        "test_my_orders.py": 7,
        "test_shopping_expirence.py": 8,
    }

    items.sort(
        key=lambda item: file_order.get(item.path.name, 999)
    )
