defmodule Say do
  @doc """
  Translate a positive integer into English.
  """
  @spec in_english(integer) :: {atom, String.t()}
  def in_english(number) do
    if number < 0 do
      {:error, "Number must be non-negative"}
    else
      number_to_words(number)
    end
  end

  defp number_to_words(0) do
    {:ok, "zero"}
  end

  defp number_to_words(number) do
    groups = split_into_groups(number)
    words = Enum.zip(groups, [:billion, :million, :thousand, :])
      |> Enum.map(fn {group, label} ->
        group_to_words(group, label)
      end)
      |> Enum.filter(& &1)
      |> Enum.join(" ")

    {:ok, words}
  end

  defp split_into_groups(number) do
    number
    |> Integer.to_string()
    |> String.reverse()
    |> String.graphemes()
    |> Enum.chunk_every(3)
    |> Enum.map(&Enum.join/1 |> String.to_integer())
    |> Enum.reverse()
  end

  defp group_to_words(0, _label) do
    nil
  end

  defp group_to_words(group, label) do
    hundreds = div(group, 100)
    remainder = rem(group, 100)

    hundreds_word =
      case hundreds do
        0 -> ""
        1 -> "one hundred "
        2 -> "two hundred "
        3 -> "three hundred "
        4 -> "four hundred "
        5 -> "five hundred "
        6 -> "six hundred "
        7 -> "seven hundred "
        8 -> "eight hundred "
        9 -> "nine hundred "
      end

    tens_word =
      case div(remainder, 10) do
        0 -> ""
        1 ->
          case rem(remainder, 10) do
            0 -> "ten"
            1 -> "eleven"
            2 -> "twelve"
            3 -> "thirteen"
            4 -> "fourteen"
            5 -> "fifteen"
            6 -> "sixteen"
            7 -> "seventeen"
            8 -> "eighteen"
            9 -> "nineteen"
          end
        2 -> "twenty "
        3 -> "thirty "
        4 -> "forty "
        5 -> "fifty "
        6 -> "sixty "
        7 -> "seventy "
        8 -> "eighty "
        9 -> "ninety "
      end

    ones_word =
      case rem(remainder, 10) do
        0 -> ""
        1 -> "one"
        2 -> "two"
        3 -> "three"
        4 -> "four"
        5 -> "five"
        6 -> "six"
        7 -> "seven"
        8 -> "eight"
        9 -> "nine"
      end

    words = String.trim([hundreds_word, tens_word, ones_word])

    case label do
      :billion -> words <> " billion"
      :million -> words <> " million"
      :thousand -> words <> " thousand"
      _ -> words
    end
  end
end