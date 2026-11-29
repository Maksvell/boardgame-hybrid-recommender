ENDPOINTS

ACCOUNT:
POST account/register //Register a new user account.
	Body:
		required string UserName - The username for the new account.
		required string Password - The password for the new account.
		required string Fullname - The full name of the user.

POST account/login //Authenticate and log in a user.
	Body:
		required string UserName - The username of the user.
		required string Password - The password of the user.

POST account/logout //Log out the current authenticated user.
	Auth: User

GET account //Retrieve the account details of the current authenticated user.
	Auth: User

PUT account //Update the account details of the current authenticated user.
	Auth: User
	Body:
		string? Fullname - The new full name of the user (optional).
		string? Description - A short description or bio for the user (optional).
		string? Interests - The user's interests (optional).

DELETE account //Delete the account of the current authenticated user.
	Auth: User

POST account/photo //Upload a photo for the current authenticated user.
	Auth: User
	Body:
		IFormFile file - The file to upload as the user's photo.

PUT account/set-main-photo/{photo_id} //Set a specific photo as the user's main photo.
	Auth: User
	Route:
		int photo_id - The ID of the photo to set as the main photo.

DELETE account/photo/{photo_id} //Delete a specific photo from the user's account.
	Auth: User
	Route:
		int photo_id - The ID of the photo to delete




USERS AND ROLES:
GET user  //Retrieve a paginated list of users.
	Auth: Moderator
	Query:
		int? PageSize - Number of users per page.
		int? PageNumber - Page number to fetch.

GET user/{id}  //Retrieve information about a specific user by ID.
	Auth: User or Moderator
	Route:
		int id - The user's ID.

GET user/{id}/roles  //Retrieve a user with their roles by ID.
	Auth: Moderator
	Route:
		int id - The user's ID.

GET user/{username}/roles  //Retrieve a user with their roles by username.
	Auth: Moderator
	Route:
		string username - The username of the user.

PUT user/{id}  //Update a user's roles.
	Auth: Admin
	Route:
		int id - The user's ID.
	Body:
		required string RoleName - Name of role

DELETE user/{id}  //Delete a specific user by ID.
	Auth: Moderator
	Route:
		int id - The user's ID.

GET role  //Retrieve a paginated list of roles.
	Query:
		int? PageSize - Number of roles per page.
		int? PageNumber - Page number to fetch.

GET role/{id}  //Retrieve details of a specific role by ID.
	Route:
		int id - The role's ID.

POST role  //Add a new role.
	Body:
		required string Name - The name of the role.

DELETE role/{id}  //Delete a role by ID.
	Route:
		int id - The role's ID.




PRODUCT:
POST product/get  //Retrieve a list of products based on the provided filters and pagination settings.
	Body:
		string? Search - Find products which have Search like substring.
		int? MinPrice, MaxPrice - Price range filters for products.
		int? MinAmountOfPlayers, MaxAmountOfPlayers - Filters based on the number of players.
		int? MinAge, MaxAge - Age suitability filters for products.
		string? OrderBy - Field to sort the products by.
		bool? InStock - Whether to include only products that are in stock.
		List<string>? TypeNames, ThemeNames, GenreNames, CategoryNames - Lists of product types, themes, genres, and categories to filter by.

GET product/{id}  //Retrieve product details for a specific product by ID.
	Route:
		int id - The product's unique identifier.

POST product //Add a new product to the system.
	Auth: Moderator
	Body:
		required string Name - The name of the product.
		required decimal Price - The price of the product.
		required int Amount - The quantity of the product available.
		string? Description - A description of the product.
		string? Publisher - The publisher of the product (if applicable).
		required int ProductTypeId - The ID of the product type.
		List<int>? ThemeIds - A list of theme IDs associated with the product.
		Additional game-related information for the product:
			int? MinAmountOfPlayers - Minimum number of players for the game.
			int? MaxAmountOfPlayers - Maximum number of players for the game.
			string? TimeOfGame - Duration of the game.
			int? AgeLimit - Age limit for the game.
			string? Author - Author of the game.
			string? Composition - Composition or components of the game.
			List<int>? GenreIds - List of genre IDs associated with the game.
			List<int>? CategoryIds - List of category IDs associated with the game.

PUT product/{id} //Update an existing product by ID.
	Auth: Moderator
	Route:
		int id - The product's ID to update.
	Body:
		string? Name - Updated product name (optional).
		decimal? Price - Updated product price (optional).
		int? Amount - Updated product quantity (optional).
		string? Description - Updated product description (optional).
		string? Publisher - Updated publisher name (optional).
		int? ProductTypeId - Updated product type ID (optional).
		List<int>? ThemeIds - Updated list of theme IDs (optional).
		Updated game-related information (optional):
			int? MinAmountOfPlayers - Updated minimum number of players for the game (optional).
			int? MaxAmountOfPlayers - Updated maximum number of players for the game (optional).
			string? TimeOfGame - Updated duration of the game (optional).
			int? AgeLimit - Updated age limit for the game (optional).
			string? Author - Updated author of the game (optional).
			string? Composition - Updated composition or components of the game (optional).
			List<int>? GenreIds - Updated list of genre IDs (optional).
			List<int>? CategoryIds - Updated list of category IDs (optional).

DELETE product/{id} //Delete a product by its ID.
	Auth: Moderator
	Route:
		int id - The ID of the product to delete.

POST product/{id}/photo //Add a photo to a product.
	Auth: Moderator
	Route:
		int id - The product's ID to which the photo will be added.
	Body:
		IFormFile file - The photo file to upload.

PUT product/{productId}/set-main-photo/{photoId} //Set a specific photo as the main photo for a product.
	Auth: Moderator
	Route:
		int productId - The product's ID.
		int photoId - The ID of the photo to set as the main photo.

DELETE product/{productId}/photo/{photoId} //Delete a specific photo from a product.
	Auth: Moderator
	Route:
		int productId - The product's ID from which the photo will be deleted.
		int photoId - The ID of the photo to delete.

POST product/{id}/file //Add a file (e.g., game rules) to a product.
	Auth: Moderator
	Route:
		int id - The product's ID to which the file will be added.
	Body:
		Name - The name of the file.
		File - The file to upload (optional).

DELETE product/{id}/file/{fileId} //Delete a file from a product.
	Auth: Moderator
	Route:
		int id - The product's ID from which the file will be deleted.
		int fileId - The ID of the file to delete.

POST product/deleted //Retrieve a list of deleted products based on the provided filters and pagination settings.
	Auth: Moderator
	Body:
		ProductParamsDto - Same as POST products/get, but for deleted products.

GET product/deleted/{id} //Retrieve details of a deleted product by ID.
	Auth: Moderator
	Route:
		int id - The ID of the deleted product.

PUT product/deleted/{id} //Restore a deleted product by ID.
	Auth: Moderator
	Route:
		int id - The ID of the deleted product to restore.

DELETE product/deleted/{id} //Permanently delete a product by ID.
	Auth: Admin
	Route:
		int id - The ID of the deleted product to permanently remove.


PRODUCT TYPE:
GET product-type //Retrieve a paginated list of product types.
	Query:
		int? PageSize - The number of items per page (optional).
		int? PageNumber - The current page number (optional).

GET product-type/{id} //Retrieve details of a specific product type by ID.
	Route:
		int id - The ID of the product type to retrieve.

POST product-type //Add a new product type to the system.
	Auth: Moderator
	Body:
		required string Name - The name of the product type.

PUT product-type/{id} //Update an existing product type by ID.
	Auth: Moderator
	Route:
		int id - The ID of the product type to update.
	Body:
		required string Name - The updated name of the product type.

DELETE product-type/{id} //Delete a specific product type by ID.
	Auth: Moderator
	Route:
		int id - The ID of the product type to delete.


THEME:
GET theme //Retrieve a paginated list of themes.
	Query:
		int? PageSize - The number of items per page (optional).
		int? PageNumber - The current page number (optional).

GET theme/{id} //Retrieve details of a specific theme by ID.
	Route:
		int id - The ID of the theme to retrieve.

POST theme //Add a new theme to the system.
Auth: Moderator
	Body:
		required string Name - The name of the theme.

PUT theme/{id} //Update an existing theme by ID.
	Auth: Moderator
	Route:
		int id - The ID of the theme to update.
	Body:
		required string Name - The updated name of the theme.

DELETE theme/{id} //Delete a specific theme by ID.
	Auth: Moderator
	Route:
		int id - The ID of the theme to delete.


GET theme-product/{id} //Retrieve details of a specific theme-product relationship by ID.
	Auth: Moderator
	Route:
		id - The ID of the theme-product relationship to retrieve.

POST theme-product //Add a new theme-product relationship to the system.
	Auth: Moderator
	Body:
		required int ThemeId - The ID of the theme.
		required int ProductId - The ID of the product.

DELETE theme-product/{id} //Delete a specific theme-product relationship by ID.
	Auth: Moderator
	Route:
		int id - The ID of the theme-product relationship to delete.


CATEGORY:
GET category //Retrieve a paginated list of categories.
	Query:
		int? PageSize - The number of items per page (optional).
		int? PageNumber - The current page number (optional).

GET category/{id} //Retrieve details of a specific category by ID.
	Route:
		int id - The ID of the category to retrieve.

POST category //Add a new category to the system.
	Auth: Moderator
	Body:
		required string Name - The name of the category.

PUT category/{id} //Update an existing category by ID.
	Auth: Moderator
	Route:
		int id - The ID of the category to update.
	Body:
		required string Name - The updated name of the category.

DELETE category/{id} //Delete a specific category by ID.
	Auth: Moderator
	Route:
		int id - The ID of the category to delete.

GET category-game/{id} //Retrieve details of a specific category-game relationship by ID.
	Auth: Moderator
	Route:
		int id - The ID of the category-game relationship to retrieve.

POST category-game //Add a new category-game relationship to the system.
	Auth: Moderator
	Body:
		required int CategoryId - The ID of the category.
		required int ProductId - The ID of the product.

DELETE category-game/{id} //Delete a specific category-game relationship by ID.
	Auth: Moderator
	Route:
		int id - The ID of the category-game relationship to delete.


GENRE:
GET genre //Retrieve a paginated list of genres.
	Query:
		int? PageSize - The number of items per page (optional).
		int? PageNumber - The current page number (optional).

GET genre/{id} //Retrieve details of a specific genre by ID.
	Route:
		int id - The ID of the genre to retrieve.

POST genre //Add a new genre to the system.
	Auth: Moderator
	Body:
		required string Name - The name of the genre.

PUT genre/{id} //Update an existing genre by ID.
	Auth: Moderator
	Route:
		int id - The ID of the genre to update.
	Body:
		required string Name - The updated name of the genre.

DELETE genre/{id} //Delete a specific genre by ID.
	Auth: Moderator
	Route:
		int id - The ID of the genre to delete.

GET genre-game/{id} //Retrieve details of a specific genre-game relationship by ID.
	Auth: Moderator
	Route:
		int id - The ID of the genre-game relationship to retrieve.

POST genre-game //Add a new genre-game relationship to the system.
	Auth: Moderator
	Body:
		required int GenreId - The ID of the genre.
		required int ProductId - The ID of the product.

DELETE genre-game/{id} //Delete a specific genre-game relationship by ID.
	Auth: Moderator
	Route:
		int id - The ID of the genre-game relationship to delete.


HISTORY:
GET history //Retrieve a paginated list of history records.
	Auth: Admin
	Query:
		int? PageNumber - Page number for pagination (optional).
		int? PageSize - Number of records per page (optional).

GET history/{id} //Retrieve a specific history record by ID.
	Auth: Admin
	Route:
		int id - The ID of the history record.

DELETE history/{id} //Delete a specific history record by ID.
	Auth: Admin
	Route:
		int id - The ID of the history record to delete.


ORDER:
GET order //Retrieve a paginated list of orders for the authenticated user.
	Auth: User
	Query:
		int? PageNumber - Page number for pagination (optional).
		int? PageSize - Number of orders per page (optional).

GET order/moderation //Retrieve a paginated list of all orders4.
	Auth: Moderator
	Query:
	int? PageNumber - Page number for pagination (optional).
	int? PageSize - Number of orders per page (optional).

GET order/{id} //Retrieve details of a specific order for the authenticated user.
	Auth: User
	Route:
	int id - The ID of the order to retrieve.

GET order/moderation/{id} //Retrieve details of a specific order.
	Auth: Moderator
	Route:
	int id - The ID of the order to retrieve.

POST order //Add a new order for the authenticated user.
	Auth: User
	Body:
		int PaymentType - The payment type (required).
		int DeliveryType - The delivery type (required).
		List ElementsOfOrder - List of products in the order (required).
			int ProductId - The ID of the product in the order (required).
			int Count - The quantity of the product (required).

DELETE order/{id} //Delete a specific order for the authenticated user.
	Auth: User
	Route:
	int id - The ID of the order to delete.

PUT order/{id} //Update the status of a specific order (worker only).
	Auth: Worker
	Route:
		int id - The ID of the order to update.
	Body:
		int Status - The updated status of the order (required).


REVIEW:
GET reviews/{productId} //Retrieve a paginated and sorted list of reviews for a product.
	Route:
		int productId - The ID of the product.
	Query:
		bool WithText - Filter to include only reviews with text (default: true).
		string? OrderBy - Sorting order for reviews (optional).

PUT reviews/{id}/{isPositive} //Add or update a reaction to a review.
	Auth: User
	Route:
		int id - The ID of the review.
		bool isPositive - Indicates whether the reaction is positive or not.

POST reviews //Add a new review for a product.
	Auth: User
	Body:
		int ProductId - The ID of the product being reviewed (required).
		string? Text - The text content of the review (optional).
		int Rating - The rating for the product (required).
		List<IFormFile>? Files - Any files associated with the review (optional).

DELETE reviews/{id} //Delete a review added by the authenticated user.
	Auth: User
	Route:
		int id - The ID of the review to delete.

DELETE reviews //Delete any review by ID (moderator only).
	Auth: Moderator
	Body:
		int id - The ID of the review to delete.