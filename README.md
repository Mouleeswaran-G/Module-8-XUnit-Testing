# Module 8 – Unit Testing
## Shopping Cart Discount Calculator

### Structure
- `src/ShoppingApp`: class library containing `DiscountCalculator`.
- `tests/ShoppingApp.Tests`: xUnit test project.

### Run tests
```bash
dotnet test ShoppingApp.sln
```

The tests cover the assignment's three listed scenarios: standard discount, zero discount, and invalid discount greater than 100. An additional test checks a negative original price, which is also rejected by the supplied class.
