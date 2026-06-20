import { useState } from "react";
import axios from "axios";

interface BookingRequest {
  resultId: string;
  provider: string;
  category: number;
  pickupLocation: string;
  from: string;
  to: string;
  driverName: string;
  documentType: number;
  documentNumber: string;
  totalPrice: number;
  currency: string;
  insuranceLevel: number;
  cancellationPolicy: number;
}

const PROVIDERS = [
  { value: "BudgetWheels", label: "BudgetWheels" },
  { value: "PremiumDrive", label: "PremiumDrive" },
  { value: "RoadRunner", label: "RoadRunner" },
];

const VEHICLE_CATEGORIES = [
  { value: 0, label: "Economy" },
  { value: 1, label: "Compact" },
  { value: 2, label: "SUV" },
  { value: 3, label: "Minivan" },
];

const DOCUMENT_TYPES = [
  { value: 0, label: "National ID" },
  { value: 1, label: "Passport" },
];

const INSURANCE_LEVELS = [
  { value: 0, label: "Basic" },
  { value: 1, label: "Standard" },
  { value: 2, label: "Premium" },
];

const CANCELLATION_POLICIES = [
  { value: 0, label: "Flexible" },
  { value: 1, label: "Moderate" },
  { value: 2, label: "Strict" },
];

const CreateForm = () => {
  const [loading, setLoading] = useState(false);
  const [successMessage, setSuccessMessage] = useState("");
  const [apiError, setApiError] = useState("");

  const [errors, setErrors] = useState<Record<string, string>>({});

  const [formData, setFormData] = useState<BookingRequest>({
    resultId: "",
    provider: "",
    category: 0,
    pickupLocation: "",
    from: "",
    to: "",
    driverName: "",
    documentType: 0,
    documentNumber: "",
    totalPrice: 0,
    currency: "GBP",
    insuranceLevel: 0,
    cancellationPolicy: 0,
  });

  const handleChange = (
    e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>,
  ) => {
    const { name, value } = e.target;

    const numericFields = [
      "category",
      "documentType",
      "totalPrice",
      "insuranceLevel",
      "cancellationPolicy",
    ];

    setFormData((prev) => ({
      ...prev,
      [name]: numericFields.includes(name) ? Number(value) : value,
    }));

    setErrors((prev) => ({
      ...prev,
      [name]: "",
    }));
  };

  const validate = () => {
    const newErrors: Record<string, string> = {};

    if (!formData.resultId.trim()) {
      newErrors.resultId = "Result ID is required";
    }

    if (!formData.provider) {
      newErrors.provider = "Provider is required";
    }

    if (!formData.pickupLocation.trim()) {
      newErrors.pickupLocation = "Pickup Location is required";
    }

    if (!formData.from) {
      newErrors.from = "From date is required";
    }

    if (!formData.to) {
      newErrors.to = "To date is required";
    }

    if (
      formData.from &&
      formData.to &&
      new Date(formData.to) < new Date(formData.from)
    ) {
      newErrors.to = "To date must be greater than or equal to From date";
    }

    if (!formData.driverName.trim()) {
      newErrors.driverName = "Driver Name is required";
    }

    if (!formData.documentNumber.trim()) {
      newErrors.documentNumber = "Document Number is required";
    }

    if (formData.totalPrice <= 0) {
      newErrors.totalPrice = "Total Price must be greater than 0";
    }

    if (!formData.currency.trim()) {
      newErrors.currency = "Currency is required";
    }

    setErrors(newErrors);

    return Object.keys(newErrors).length === 0;
  };

  const resetForm = () => {
    setFormData({
      resultId: "",
      provider: "",
      category: 0,
      pickupLocation: "",
      from: "",
      to: "",
      driverName: "",
      documentType: 0,
      documentNumber: "",
      totalPrice: 0,
      currency: "GBP",
      insuranceLevel: 0,
      cancellationPolicy: 0,
    });
  };

  const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    setSuccessMessage("");
    setApiError("");

    if (!validate()) {
      return;
    }

    try {
      setLoading(true);

      await axios.post("https://localhost:44380/cars/book", formData);

      setSuccessMessage("Booking created successfully.");

      resetForm();
    } catch (error) {
      console.error(error);
      setApiError("Failed to create booking.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="mx-auto max-w-5xl p-6">
      <div className="rounded-xl border bg-white p-6 shadow">
        <h1 className="mb-6 text-2xl font-bold">Car Booking Form</h1>

        {successMessage && (
          <div className="mb-4 rounded-md border border-green-300 bg-green-50 p-3 text-green-700">
            {successMessage}
          </div>
        )}

        {apiError && (
          <div className="mb-4 rounded-md border border-red-300 bg-red-50 p-3 text-red-700">
            {apiError}
          </div>
        )}

        <form
          onSubmit={handleSubmit}
          className="grid grid-cols-1 gap-4 md:grid-cols-2"
        >
          {/* Result ID */}
          <div>
            <label className="mb-1 block text-sm font-medium">Result ID</label>
            <input
              type="text"
              name="resultId"
              value={formData.resultId}
              onChange={handleChange}
              className="w-full rounded-lg border p-2"
            />
            {errors.resultId && (
              <p className="mt-1 text-sm text-red-500">{errors.resultId}</p>
            )}
          </div>

          {/* Provider */}
          <div>
            <label className="mb-1 block text-sm font-medium">Provider</label>
            <select
              name="provider"
              value={formData.provider}
              onChange={handleChange}
              className="w-full rounded-lg border p-2"
            >
              <option value="">Select Provider</option>

              {PROVIDERS.map((item) => (
                <option key={item.value} value={item.value}>
                  {item.label}
                </option>
              ))}
            </select>

            {errors.provider && (
              <p className="mt-1 text-sm text-red-500">{errors.provider}</p>
            )}
          </div>

          {/* Category */}
          <div>
            <label className="mb-1 block text-sm font-medium">Category</label>
            <select
              name="category"
              value={formData.category}
              onChange={handleChange}
              className="w-full rounded-lg border p-2"
            >
              {VEHICLE_CATEGORIES.map((item) => (
                <option key={item.value} value={item.value}>
                  {item.label}
                </option>
              ))}
            </select>
          </div>

          {/* Pickup Location */}
          <div>
            <label className="mb-1 block text-sm font-medium">
              Pickup Location
            </label>
            <input
              type="text"
              name="pickupLocation"
              value={formData.pickupLocation}
              onChange={handleChange}
              className="w-full rounded-lg border p-2"
            />
            {errors.pickupLocation && (
              <p className="mt-1 text-sm text-red-500">
                {errors.pickupLocation}
              </p>
            )}
          </div>

          {/* From */}
          <div>
            <label className="mb-1 block text-sm font-medium">From Date</label>
            <input
              type="date"
              name="from"
              value={formData.from}
              onChange={handleChange}
              className="w-full rounded-lg border p-2"
            />
            {errors.from && (
              <p className="mt-1 text-sm text-red-500">{errors.from}</p>
            )}
          </div>

          {/* To */}
          <div>
            <label className="mb-1 block text-sm font-medium">To Date</label>
            <input
              type="date"
              name="to"
              value={formData.to}
              onChange={handleChange}
              min={formData.from}
              className="w-full rounded-lg border p-2"
            />
            {errors.to && (
              <p className="mt-1 text-sm text-red-500">{errors.to}</p>
            )}
          </div>

          {/* Driver Name */}
          <div>
            <label className="mb-1 block text-sm font-medium">
              Driver Name
            </label>
            <input
              type="text"
              name="driverName"
              value={formData.driverName}
              onChange={handleChange}
              className="w-full rounded-lg border p-2"
            />
            {errors.driverName && (
              <p className="mt-1 text-sm text-red-500">{errors.driverName}</p>
            )}
          </div>

          {/* Document Type */}
          <div>
            <label className="mb-1 block text-sm font-medium">
              Document Type
            </label>
            <select
              name="documentType"
              value={formData.documentType}
              onChange={handleChange}
              className="w-full rounded-lg border p-2"
            >
              {DOCUMENT_TYPES.map((item) => (
                <option key={item.value} value={item.value}>
                  {item.label}
                </option>
              ))}
            </select>
          </div>

          {/* Document Number */}
          <div>
            <label className="mb-1 block text-sm font-medium">
              Document Number
            </label>
            <input
              type="text"
              name="documentNumber"
              value={formData.documentNumber}
              onChange={handleChange}
              className="w-full rounded-lg border p-2"
            />
            {errors.documentNumber && (
              <p className="mt-1 text-sm text-red-500">
                {errors.documentNumber}
              </p>
            )}
          </div>

          {/* Total Price */}
          <div>
            <label className="mb-1 block text-sm font-medium">
              Total Price
            </label>
            <input
              type="number"
              name="totalPrice"
              value={formData.totalPrice}
              onChange={handleChange}
              min="0"
              step="0.01"
              className="w-full rounded-lg border p-2"
            />
            {errors.totalPrice && (
              <p className="mt-1 text-sm text-red-500">{errors.totalPrice}</p>
            )}
          </div>

          {/* Currency */}
          <div>
            <label className="mb-1 block text-sm font-medium">Currency</label>
            <input
              type="text"
              name="currency"
              value={formData.currency}
              onChange={handleChange}
              className="w-full rounded-lg border p-2"
            />
            {errors.currency && (
              <p className="mt-1 text-sm text-red-500">{errors.currency}</p>
            )}
          </div>

          {/* Insurance */}
          <div>
            <label className="mb-1 block text-sm font-medium">
              Insurance Level
            </label>
            <select
              name="insuranceLevel"
              value={formData.insuranceLevel}
              onChange={handleChange}
              className="w-full rounded-lg border p-2"
            >
              {INSURANCE_LEVELS.map((item) => (
                <option key={item.value} value={item.value}>
                  {item.label}
                </option>
              ))}
            </select>
          </div>

          {/* Cancellation */}
          <div>
            <label className="mb-1 block text-sm font-medium">
              Cancellation Policy
            </label>
            <select
              name="cancellationPolicy"
              value={formData.cancellationPolicy}
              onChange={handleChange}
              className="w-full rounded-lg border p-2"
            >
              {CANCELLATION_POLICIES.map((item) => (
                <option key={item.value} value={item.value}>
                  {item.label}
                </option>
              ))}
            </select>
          </div>

          <div className="md:col-span-2 mt-4">
            <button
              type="submit"
              disabled={loading}
              className="w-full rounded-lg bg-blue-600 px-4 py-3 font-medium text-white hover:bg-blue-700 disabled:cursor-not-allowed disabled:opacity-50"
            >
              {loading ? "Booking..." : "Book Car"}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default CreateForm;