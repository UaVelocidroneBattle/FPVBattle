import { create } from 'zustand';
import { getApiPilotsAll } from '../api/client';
import { LoadingStates } from '../lib/loadingStates';

export interface PilotsState {
  state: LoadingStates;
  pilots: string[];
}

export interface PilotsActions {
  fetchPilots: () => Promise<void>;
}

export type PilotsStore = PilotsState & PilotsActions;

export const usePilotsStore = create<PilotsStore>()((set, get) => ({
  state: 'Idle',
  pilots: [],

  fetchPilots: async () => {
    if (get().state === 'Loading') return;

    set({ state: 'Loading' });

    try {
      const result = await getApiPilotsAll();
      set({
        state: 'Loaded',
        pilots: result.data || []
      });
    } catch {
      set({
        state: 'Error',
        pilots: []
      });
    }
  },
}));
