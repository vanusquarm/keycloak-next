"use client";

import { signIn, signOut, useSession } from "next-auth/react";
import BackendData from "@/components/BackendData";
import { LogIn, LogOut, User } from "lucide-react";

export default function Home() {
  const { data: session, status } = useSession();

  if (status === "loading") {
    return (
      <div className="flex items-center justify-center min-h-screen">
        <div className="animate-pulse text-xl font-semibold">Loading Session...</div>
      </div>
    );
  }

  return (
    <main className="max-w-4xl mx-auto p-8">
      <div className="bg-white shadow-xl rounded-2xl p-8 border border-slate-100">
        <h1 className="text-3xl font-bold text-slate-900 mb-6">
          Fullstack Keycloak Auth Demo
        </h1>

        {!session ? (
          <div className="text-center py-12">
            <p className="text-slate-600 mb-8 text-lg">
              Securely authenticate using Keycloak PKCE flow and access protected .NET resources.
            </p>
            <button
              onClick={() => signIn("keycloak")}
              className="bg-indigo-600 hover:bg-indigo-700 text-white px-8 py-3 rounded-full font-bold transition flex items-center gap-2 mx-auto"
            >
              <LogIn size={20} />
              Sign In with Keycloak
            </button>
          </div>
        ) : (
          <div>
            <div className="flex items-center justify-between border-b pb-6 mb-6">
              <div className="flex items-center gap-4">
                <div className="bg-indigo-100 p-3 rounded-full">
                  <User className="text-indigo-600" size={32} />
                </div>
                <div>
                  <h2 className="text-xl font-bold">{session.user?.name}</h2>
                  <p className="text-slate-500">{session.user?.email}</p>
                </div>
              </div>
              <button
                onClick={() => signOut()}
                className="text-slate-500 hover:text-red-600 flex items-center gap-2 transition"
              >
                <LogOut size={18} />
                Sign Out
              </button>
            </div>

            <div className="space-y-4">
              <h3 className="text-lg font-semibold text-slate-800">
                Connected Backend Services
              </h3>
              <BackendData />
            </div>
          </div>
        )}
      </div>

      <footer className="mt-12 text-center text-slate-400 text-sm">
        Next.js Frontend (PKCE) • .NET Core Backend (mTLS) • Keycloak IAM
      </footer>
    </main>
  );
}
