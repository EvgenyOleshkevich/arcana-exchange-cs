namespace arcana_exchange_cs.Exceptions;

public class PlayerNotFoundException(long playerId)
    : Exception($"Player not found: {playerId}");

public class CardNotFoundException(long cardId)
    : Exception($"Unknown card id: {cardId}");

public class InvalidHoyolabJsonException(string message, Exception? inner = null)
    : Exception(message, inner);

public class InvalidHoyolabHtmlException(string message, Exception? inner = null)
    : Exception(message, inner);

public class TooManyRequestsException(string message)
    : Exception(message);

public class ExternalApiException(string message, Exception? inner = null)
    : Exception(message, inner);

public class BadRequestException(string message)
    : Exception(message);