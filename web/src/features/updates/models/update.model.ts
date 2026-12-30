export type UpdateStatus = 'NONE' | 'AVAILABLE' | 'INSTALLING' | 'CANCELLED' | 'FAILED'

export interface UpdateState {
  status: UpdateStatus
  version: string | null
}
