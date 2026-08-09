namespace BaseCore.Helpers.Constants.Globals
{
    public enum ResponseCodeEnum
    {
        // Code API
        SUCCESS = 200,
        ERR_SYSTEM = -500,
        ERR_WRONG_INPUT = -101,
        ERR_WRONG_USERNAME_PASS = -102,
        ERR_INVALID_TOKEN = -401,
        ERR_INVALID_DATA = -400,
        ERR_DDOS = -402,
        ERR_API_NOT_FOUND = -403,
        ERR_DATA_NOT_FOUND = -404,
        ERR_WALLET_EXIST = -405,
        ERR_SESSION = -406,
        ERR_TIME_OUT = -408,
        ERR_SYMTEM = -500,

        // Code Validator (-600< and >-700)
        VLD_REQUIRED = -601,
        VLD_MAX_LENGTH = -602,
        VLD_MIN_LENGTH = -603,
        VLD_RANGE_LENGTH = -604,
        VLD_NOT_NEGATIVE = -605,
        VLD_GREATER_THAN_ZERO = -606,
        VLD_MUST_BE_INTEGER = -607,
        VLD_MUST_BE_VALID_TIME_FORMAT = -608
    }
}
