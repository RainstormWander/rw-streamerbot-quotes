// - - - Variables - - - //

const listOfQuotesElement = document.getElementById("listOfQuotes");
const searchInputElement = document.getElementById("searchInput");
const searchButtonElement = document.getElementById("searchButton");
const resetButtonElement = document.getElementById("resetButton");

// - - - Event Listeners - - - //

searchButtonElement.addEventListener("click", SearchButtonPressed);
resetButtonElement.addEventListener("click", ResetButtonPressed);

searchInputElement.addEventListener("keypress", function (event) {
  if (event.key === "Enter") {
    event.preventDefault();
    searchButtonElement?.click();
  }
});

// - - - Top Level - - - //

/* - replacing with just RenderSearchResults() since that now provides this functionality; keeping for reference for now
// in our html template we start with a __QUOTES_DATA_PLACEHOLDER__ bit of text that's just intended as a pre-runtime text placeholder
// literally just a string of chars that the C# code will search for and then replace; doesn't have any value of its own beyond that functionality
// C# writes data into first script tag in the index-template.html by replacing the __QUOTES_DATA_PLACEHOLDER__ text
// then the browser executes that tag, so the array/list of quotes lands in the window.QUOTES variable
// then we iterate over each quote in the list of quotes we've just generated and assigned to window.QUOTES
// on each iteration, we create an li element, and assign its text content, i.e. whichever quote we're on for that iteration
// and then finally we append that li to our listOfQuotesElement, which is the initially empty ul element we have in our index-template.html/on our index.html page
for (const quote of window.QUOTES) {
  const li = document.createElement("li");
  li.textContent = quote.Display;
  listOfQuotesElement.appendChild(li);
} */

RenderQuoteList(window.QUOTES);

// - - - Function Declarations - - - //

// purpose: function that runs when search button is pressed
// get value of searchInputElement
// iterate over quotes list to see if input exactly matches any of the QuoteeUsername values
// and also add that quote to a temporary list so we can display it in RenderQuoteList()
// finally, render search results
function SearchButtonPressed() {
  const userSearchInput = searchInputElement.value.toLowerCase();
  const userQuotesList = [];

  for (const quote of window.QUOTES) {
    if (quote.QuoteeUsername.toLowerCase().includes(userSearchInput)) {
      userQuotesList.push(quote);
    }
  }
  RenderQuoteList(userQuotesList);
}

// purpose: render quote list
// initilaize placeholder ul to ""
// check whether the list of quotes we've just created based on username is 0
// if 0, we haven't found any matching quotes, and we display a username not found message and exit the function
// else, iterate through our list of user quotes and display each via creating li elements
function RenderQuoteList(userQuotesList) {
  listOfQuotesElement.innerHTML = "";
  if (userQuotesList.length === 0) {
    listOfQuotesElement.textContent = "Username not found.";
    return;
  }
  for (const quote of userQuotesList) {
    const li = document.createElement("li");
    li.textContent = quote.Display;
    listOfQuotesElement.appendChild(li);
  }
}

// purpose: function that runs when reset button is pressed
// calls the render function to display all quotes again
// also clears user input in the search box so we return to our "enter username" placeholder
function ResetButtonPressed() {
  RenderQuoteList(window.QUOTES);
  searchInputElement.value = "";
}