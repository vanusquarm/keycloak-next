"use client";

import { useState } from "react";
import apiClient from "@/services/apiClient";
import { Loader2, Database, ShieldCheck } from "lucide-react";

export default function BackendData() {
  const [userData, setUserData] = useState<any>(null);
  const [adminData, setAdminData] = useState<any>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchData = async (endpoint: string, setter: (val: any) => void) => {
    setLoading(true);
    setError(null);
    try {
      const response = await apiClient.get(`/secure/${endpoint}`);
      setter(response.data);
    } catch (err: any) {
      setError(err.response?.data?.message || err.message || "Request failed");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="mt-8 space-y-6">
      <div className="flex gap-4">
        <button
          onClick={() => fetchData("user-info", setUserData)}
          disabled={loading}
          className="bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-lg flex items-center gap-2 transition disabled:opacity-50"
        >
          {loading ? <Loader2 className="animate-spin" /> : <ShieldCheck size={20} />}
          Get User Info (PKCE)
        </button>
        <button
          onClick={() => fetchData("admin-data", setAdminData)}
          disabled={loading}
          className="bg-purple-600 hover:bg-purple-700 text-white px-4 py-2 rounded-lg flex items-center gap-2 transition disabled:opacity-50"
        >
          {loading ? <Loader2 className="animate-spin" /> : <Database size={20} />}
          Get Admin Data (mTLS)
        </button>
      </div>

      {error && (
        <div className="bg-red-100 border border-red-400 text-red-700 px-4 py-3 rounded">
          {error}
        </div>
      )}

      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
        {userData && (
          <div className="p-4 bg-gray-50 border rounded-lg shadow-sm">
            <h3 className="font-bold mb-2 text-gray-800">User Claims (from Token):</h3>
            <pre className="text-xs overflow-auto max-h-60 bg-white p-2 border">
              {JSON.stringify(userData, null, 2)}
            </pre>
          </div>
        )}
        {adminData && (
          <div className="p-4 bg-gray-50 border rounded-lg shadow-sm">
            <h3 className="font-bold mb-2 text-gray-800">M2M Interaction (mTLS):</h3>
            <pre className="text-xs overflow-auto max-h-60 bg-white p-2 border">
              {JSON.stringify(adminData, null, 2)}
            </pre>
          </div>
        )}
      </div>
    </div>
  );
}
