"""Reference framing shared by the device/Windows contract tests."""

from __future__ import annotations

import codecs
from dataclasses import dataclass


REQUEST_END = "{|}"
RESPONSE_END = "{[|]}"
ENCODING = "utf-16le"


def encode_request(name: str, payload: str = "") -> bytes:
    return f"{name}={payload}{REQUEST_END}".encode(ENCODING)


def encode_response(name: str, result: str = "") -> bytes:
    return f"{name}={result}{RESPONSE_END}".encode(ENCODING)


def split_message(message: str) -> tuple[str, str]:
    name, separator, payload = message.partition("=")
    if not separator or not name:
        raise ValueError(f"Invalid protocol message: {message!r}")
    return name, payload


@dataclass(frozen=True)
class Message:
    name: str
    payload: str


class StreamDecoder:
    """Incremental UTF-16LE decoder that also handles split delimiters/characters."""

    def __init__(self, delimiter: str):
        self.delimiter = delimiter
        self._decoder = codecs.getincrementaldecoder(ENCODING)()
        self._text = ""

    def feed(self, data: bytes) -> list[Message]:
        self._text += self._decoder.decode(data)
        messages: list[Message] = []
        while self.delimiter in self._text:
            raw, self._text = self._text.split(self.delimiter, 1)
            if raw:
                name, payload = split_message(raw)
                messages.append(Message(name, payload))
        return messages

