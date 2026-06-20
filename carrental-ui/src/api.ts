const API_BASE = "https://localhost:44380";

export async function searchCars(params: {
  pickup: string;
  from: string;
  to: string;
  category?: number;
}) {
  const query = new URLSearchParams();

  query.append("pickup", params.pickup);
  query.append("from", params.from);
  query.append("to", params.to);

  if (params.category !== undefined) {
    query.append("category", params.category.toString());
  }

  const response = await fetch(
    `${API_BASE}/cars/search?${query.toString()}`
  );

  if (!response.ok) {
    const error = await response.json();
    throw new Error(error.error);
  }

  return response.json();
}