import { useEffect, useState } from "react";
import axios from "axios";
import SearchResults from "./SearchResults";

interface Option {
  value: string | number;
  label: string;
}

interface SearchForm {
  pickup: string;
  from: string;
  to: string;
  category: number;
}

interface ValidationErrors {
  pickup?: string;
  from?: string;
  to?: string;
}

export interface SearchResult {
  resultId: string;
  provider: string;
  category: number;
  perDayRate: number;
  totalPrice: number;
  currency: string;
  insuranceLevel: number;
  cancellationPolicy: number;
}

const categoryOptions: Option[] = [
  { value: 0, label: "Economy" },
  { value: 1, label: "Compact" },
  { value: 2, label: "SUV" },
  { value: 3, label: "Minivan" },
];

const api = axios.create({
  baseURL: "https://localhost:44380",
});

const Search = () => {
  const [locations, setLocations] = useState<Option[]>([]);
  const [loadingLocations, setLoadingLocations] = useState(false);
  const [searching, setSearching] = useState(false);

  const [searchResults, setSearchResults] = useState<SearchResult[]>([]);
  const [hasSearched, setHasSearched] = useState(false);

  const [formData, setFormData] = useState<SearchForm>({
    pickup: "",
    from: "",
    to: "",
    category: 1,
  });

  const [errors, setErrors] = useState<ValidationErrors>({});

  useEffect(() => {
    loadLocations();
  }, []);

  const loadLocations = async () => {
    try {
      setLoadingLocations(true);

      const response = await api.get<string[]>("/cars/locations");

      const options = response.data.map((location) => ({
        value: location,
        label: location,
      }));

      setLocations(options);

      if (options.length > 0) {
        setFormData((prev) => ({
          ...prev,
          pickup: String(options[0].value),
        }));
      }
    } catch (error) {
      console.error("Failed to load locations", error);
    } finally {
      setLoadingLocations(false);
    }
  };

  const handleChange = (
    e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>,
  ) => {
    const { name, value } = e.target;

    setFormData((prev) => ({
      ...prev,
      [name]: name === "category" ? Number(value) : value,
    }));

    setErrors((prev) => ({
      ...prev,
      [name]: "",
    }));
  };

  const validate = () => {
    const newErrors: ValidationErrors = {};

    if (!formData.pickup) {
      newErrors.pickup = "Pickup location is required";
    }

    if (!formData.from) {
      newErrors.from = "From date is required";
    }

    if (!formData.to) {
      newErrors.to = "To date is required";
    }

    if (formData.from && formData.to) {
      const fromDate = new Date(formData.from);
      const toDate = new Date(formData.to);

      if (toDate < fromDate) {
        newErrors.to = "To date must be after From date";
      }
    }

    const today = new Date().toISOString().split("T")[0];

    if (formData.from && formData.from < today) {
      newErrors.from = "From date cannot be in the past";
    }

    setErrors(newErrors);

    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (!validate()) {
      return;
    }

    try {
      setSearching(true);

      const response = await api.get<SearchResult[]>("/cars/search", {
        params: {
          pickup: formData.pickup,
          from: formData.from,
          to: formData.to,
          category: formData.category,
        },
      });

      setSearchResults(response.data);
      setHasSearched(true);
    } catch (error) {
      console.error("Search failed", error);

      setSearchResults([]);
      setHasSearched(true);
    } finally {
      setSearching(false);
    }
  };

  return (
    <>
      <div className="mx-auto max-w-xl p-6">
        <form
          onSubmit={handleSubmit}
          className="space-y-4 rounded-lg border p-6 shadow"
        >
          <h2 className="text-xl font-semibold">Car Search</h2>

          <div>
            <label className="mb-1 block text-sm font-medium">
              Pickup Location
            </label>

            <select
              name="pickup"
              value={formData.pickup}
              onChange={handleChange}
              disabled={loadingLocations}
              className="w-full rounded-md border p-2"
            >
              <option value="">Select Location</option>

              {locations.map((option) => (
                <option key={option.value} value={option.value}>
                  {option.label}
                </option>
              ))}
            </select>

            {errors.pickup && (
              <p className="mt-1 text-sm text-red-500">{errors.pickup}</p>
            )}
          </div>

          <div>
            <label className="mb-1 block text-sm font-medium">From Date</label>

            <input
              type="date"
              name="from"
              value={formData.from}
              onChange={handleChange}
              min={new Date().toISOString().split("T")[0]}
              className="w-full rounded-md border p-2"
            />

            {errors.from && (
              <p className="mt-1 text-sm text-red-500">{errors.from}</p>
            )}
          </div>

          <div>
            <label className="mb-1 block text-sm font-medium">To Date</label>

            <input
              type="date"
              name="to"
              value={formData.to}
              onChange={handleChange}
              min={formData.from}
              className="w-full rounded-md border p-2"
            />

            {errors.to && (
              <p className="mt-1 text-sm text-red-500">{errors.to}</p>
            )}
          </div>

          <div>
            <label className="mb-1 block text-sm font-medium">Category</label>

            <select
              name="category"
              value={formData.category}
              onChange={handleChange}
              className="w-full rounded-md border p-2"
            >
              {categoryOptions.map((option) => (
                <option key={option.value} value={option.value}>
                  {option.label}
                </option>
              ))}
            </select>
          </div>

          <button
            type="submit"
            disabled={searching}
            className="w-full rounded-md bg-blue-600 px-4 py-2 text-white disabled:opacity-50"
          >
            {searching ? "Searching..." : "Search"}
          </button>
        </form>
      </div>

      {hasSearched &&
        (searchResults.length > 0 ? (
          <SearchResults results={searchResults} />
        ) : (
          <h2 className="mt-6 text-center text-lg font-medium">
            No results found
          </h2>
        ))}
    </>
  );
};

export default Search;
