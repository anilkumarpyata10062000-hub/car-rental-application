import { useNavigate } from "react-router-dom";
import type { SearchResult } from "./Search";

interface SearchResultsProps {
  results: SearchResult[];
}

const categoryMap: Record<number, string> = {
  0: "Economy",
  1: "Compact",
  2: "SUV",
  3: "Minivan",
};

const insuranceMap: Record<number, string> = {
  0: "Basic",
  1: "Premium",
};

const cancellationMap: Record<number, string> = {
  0: "Non Refundable",
  1: "Partial Refund",
  2: "Free Cancellation",
};

const SearchResults = ({ results }: SearchResultsProps) => {
  const navigate = useNavigate();

  const handleBook = (item: SearchResult) => {
    navigate("/book", {
      state: item,
    });
  };

  return (
    <div className="mx-auto mt-6 max-w-5xl p-6">
      <h2 className="mb-4 text-2xl font-bold">Available Cars</h2>

      <div className="space-y-4">
        {results.map((item) => (
          <div key={item.resultId} className="rounded-lg border p-5 shadow">
            <div className="mb-4 flex items-center justify-between">
              <h3 className="text-xl font-semibold">{item.provider}</h3>

              <button
                onClick={() => handleBook(item)}
                className="rounded-md bg-green-600 px-4 py-2 text-white hover:bg-green-700"
              >
                Book
              </button>
            </div>

            <div className="grid grid-cols-2 gap-4 md:grid-cols-3">
              <div>
                <p className="text-sm text-gray-500">Category</p>
                <p>{categoryMap[item.category]}</p>
              </div>

              <div>
                <p className="text-sm text-gray-500">Per Day Rate</p>
                <p>
                  {item.currency} {item.perDayRate}
                </p>
              </div>

              <div>
                <p className="text-sm text-gray-500">Total Price</p>
                <p>
                  {item.currency} {item.totalPrice}
                </p>
              </div>

              <div>
                <p className="text-sm text-gray-500">Insurance</p>
                <p>{insuranceMap[item.insuranceLevel]}</p>
              </div>

              <div>
                <p className="text-sm text-gray-500">Cancellation</p>
                <p>{cancellationMap[item.cancellationPolicy]}</p>
              </div>

              <div>
                <p className="text-sm text-gray-500">Result ID</p>
                <p className="truncate">{item.resultId}</p>
              </div>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
};

export default SearchResults;