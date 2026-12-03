import { useEffect, useState } from "react";
import "./SavedInformationSuggestions.css";

export type SavedInformationSuggestion = {
  id: number;
  section: string;
  name: string;
  fields: Record<string, string>;
};

type Props = {
  section: string;
  query: string;
  onSelect: (item: SavedInformationSuggestion) => void;
};

export default function SavedInformationSuggestions({
  section,
  query,
  onSelect
}: Props) {
  const [results, setResults] = useState<{
    section: string;
    query: string;
    items: SavedInformationSuggestion[];
  } | null>(null);

  const searchQuery = query.trim();

  useEffect(() => {
    if (searchQuery.length < 2) return;

    const controller = new AbortController();

    const timeout = setTimeout(async () => {
      try {
        const params = new URLSearchParams({
          section,
          query: searchQuery
        });

        const response = await fetch(
          `/api/saved-information?${params}`,
          { signal: controller.signal }
        );

        if (!response.ok) {
          throw new Error("Kunde inte hämta förslag.");
        }

        const items: SavedInformationSuggestion[] =
          await response.json();

        if (!controller.signal.aborted) {
          setResults({
            section,
            query: searchQuery,
            items
          });
        }
      } catch (error) {
        if (!controller.signal.aborted) {
          console.error(
            "Kunde inte hämta sparad information:",
            error
          );
        }
      }
    }, 300);

    return () => {
      clearTimeout(timeout);
      controller.abort();
    };
  }, [section, searchQuery]);

  const suggestions =
    results?.section === section &&
    results.query === searchQuery
      ? results.items
      : [];

  if (
    searchQuery.length < 2 ||
    suggestions.length === 0
  ) {
    return null;
  }

  return (
    <div className="saved-information-suggestions">
      {suggestions.map(item => (
        <button
          key={item.id}
          type="button"
          className="saved-suggestion-item"
          onClick={() => onSelect(item)}
        >
          {item.name}
        </button>
      ))}
    </div>
  );
}
