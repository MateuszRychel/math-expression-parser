# Math Expression Parser (ONP)

Aplikacja konsolowa napisana w języku C#, umożliwiająca konwersję wyrażeń matematycznych do odwrotnej notacji polskiej (ONP) oraz obliczanie ich wartości dla podanej zmiennej `x`.

Projekt zaliczeniowy zrealizowany w ramach laboratoriów z przedmiotu **Wprowadzenie do informatyki** na Uniwersytecie Ekonomicznym w Katowicach.

## Funkcjonalności

- Konwersja wyrażeń matematycznych do ONP.
- Uwzględnianie priorytetów operatorów matematycznych.
- Podstawianie wartości zmiennej `x`.
- Obsługa niejawnego mnożenia, np. `4x`.
- Obsługa dodawania, odejmowania, mnożenia, dzielenia oraz potęgowania.
- Wykrywanie niepoprawnych wyrażeń i dzielenia przez zero.

## Przykład działania

**Dane wejściowe:**

- Funkcja: `y = 4x^2 + 3x + 2`
- Wartość x: `2`

**Wynik:**

- Przygotowana funkcja: `4*x^2+3*x+2`
- Zapis ONP: `4 2 2 ^ * 3 2 * + 2 +`
- Wartość funkcji: `24`

## Wykorzystane zagadnienia

- Stosy (`Stack`)
- Listy (`List`)
- Słowniki (`Dictionary`)
- Algorytm konwersji wyrażeń do ONP
- Operacje na ciągach znaków
- Walidacja danych wejściowych

## Realizacja projektu

Większość kodu, w tym mechanizm konwersji wyrażeń do ONP, obsługę priorytetów oraz logikę wykonywania działań matematycznych, zaimplementowałem samodzielnie.

Przy implementacji mechanizmu dodawania i pobierania operandów ze stosu skorzystałem ze wsparcia.

## Ograniczenia

Obecna wersja programu nie obsługuje nawiasów, ujemnych stałych liczbowych ani liczb dziesiętnych w wyrażeniu wejściowym.

## Technologie

- C#
- .NET
