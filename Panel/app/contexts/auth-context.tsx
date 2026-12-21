import { createContext, useContext, useEffect, useState, type ReactNode } from "react";
import { authApi } from "~/features/auth/api/auth-api";
import type { AccountUser, OtpSendOutput, UserProfileUpdateInput } from "~/features/auth/models/account";
import {
  AUTH_TOKEN_CHANGED_EVENT,
  clearAuthToken,
  getAuthToken,
  setAuthToken,
} from "~/shared/http/auth-token";

interface AuthContextValue {
  isAuthenticated: boolean;
  isReady: boolean;
  currentUser: AccountUser | null;
  sendOtp: (phoneNumber: string) => Promise<OtpSendOutput>;
  verifyOtp: (phoneNumber: string, code: string) => Promise<AccountUser>;
  updateProfile: (input: UserProfileUpdateInput) => Promise<void>;
  logout: () => void;
}

const AuthContext = createContext<AuthContextValue | null>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [currentUser, setCurrentUser] = useState<AccountUser | null>(null);
  const [isReady, setIsReady] = useState(false);

  useEffect(() => {
    let active = true;
    let observedToken: string | null | undefined;
    let requestId = 0;

    const syncAuth = () => {
      const token = getAuthToken();
      if (token === observedToken) return;
      observedToken = token;
      const currentRequest = ++requestId;

      if (!token) {
        setCurrentUser(null);
        setIsReady(true);
        return;
      }

      setIsReady(false);
      void authApi.profile()
        .then((user) => {
          if (active && currentRequest === requestId && getAuthToken() === token) setCurrentUser(user);
        })
        .catch(() => {
          if (active && currentRequest === requestId) setCurrentUser(null);
        })
        .finally(() => {
          if (active && currentRequest === requestId) setIsReady(true);
        });
    };

    syncAuth();
    window.addEventListener(AUTH_TOKEN_CHANGED_EVENT, syncAuth);
    window.addEventListener("focus", syncAuth);
    const interval = window.setInterval(syncAuth, 1000);

    return () => {
      active = false;
      requestId++;
      window.removeEventListener(AUTH_TOKEN_CHANGED_EVENT, syncAuth);
      window.removeEventListener("focus", syncAuth);
      window.clearInterval(interval);
    };
  }, []);

  const sendOtp = async (phoneNumber: string) => {
    return authApi.sendOtp({ phoneNumber });
  };

  const verifyOtp = async (phoneNumber: string, code: string) => {
    const { token, expiresAt } = await authApi.verifyOtp({ phoneNumber, code });
    setAuthToken(token, expiresAt);
    try {
      const user = await authApi.profile();
      setCurrentUser(user);
      return user;
    } catch (error) {
      setCurrentUser(null);
      throw error;
    }
  };

  const logout = () => {
    clearAuthToken();
    setCurrentUser(null);
  };

  const updateProfile = async (input: UserProfileUpdateInput) => {
    const updated = await authApi.updateProfile(input);
    setCurrentUser((current) =>
      current ? { ...current, ...updated } : current
    );
  };

  return (
    <AuthContext.Provider
      value={{ isAuthenticated: currentUser !== null, isReady, currentUser, sendOtp, verifyOtp, updateProfile, logout }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) throw new Error("useAuth must be used within an AuthProvider");
  return context;
}
