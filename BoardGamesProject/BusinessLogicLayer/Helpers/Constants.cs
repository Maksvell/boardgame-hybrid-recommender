namespace BusinessLogicLayer.Helpers;

public static class Constants
{
    public const int REFRESH_TOKEN_EXPIRY_TIME = 30; //days
    public const int ACCESS_TOKEN_EXPIRY_TIME = 7;
    public const int TWO_WEEKS = 14;
    public const int GAME_TYPE_ID = 2;

    public const string USER_PHOTO_FOLDER = "user-photo";
    public const string PRODUCT_PHOTO_FOLDER = "product-photo";
    public const string REVIEW_PHOTO_FOLDER = "review-photo";
    public const string GAME_FILES_FOLDER = "game-files";

    public const string PAYMENT_METHOD_CARD = "card";
    public const string MODE_PAYMENT = "payment";
    public const string USD_CURRENCY = "usd";
    public const int AMOUNT_OF_CENTS_IN_DOLLAR = 100;
    public const string SUCCESS_URL = "http://localhost:5173/success-checkout";
    public const string CANCEL_URL = "http://localhost:5173/failure-checkout";

    public const string POSTGRES_UPDATE_EXCEPTION_SQL_STATE = "23505";
    public const string UNIQUE_NAME_OF_OBJECT = "Name";

    public const string EMAIL_HTML_TEMPLATES_PATH = "../BusinessLogicLayer/Templates/Email/";
    public const string EMAIL_FROM_NAME = "BGS";
    public const string EMAIL_LOGO_REFERENCE = "https://www.google.com";
}