import {
  AlertCircle,
  BedDouble,
  Calendar,
  CalendarPlus,
  FileText,
  FlaskConical,
  LayoutDashboard,
  Menu,
  Package,
  PawPrint,
  Receipt,
  RotateCcw,
  Search,
  Stethoscope,
  Syringe,
  UserCheck,
  Users,
  X,
} from 'lucide-react';
import {useCallback, useEffect, useMemo, useRef, useState} from 'react';
import {requestClinicApi} from './utils/api.ts';
import {AppointmentsView} from './components/AppointmentsView.tsx';
import {InpatientView} from './components/InpatientView.tsx';
import {LabView} from './components/LabView.tsx';
import {
  AppointmentModal,
  MedicationModal,
  OwnerModal,
  PatientModal,
} from './components/Modals.tsx';
import {OverviewView, type DoctorTab} from './components/OverviewView.tsx';
import {
  OwnerPortalView,
  type OwnerSection,
} from './components/OwnerPortalView.tsx';
import {OwnersView} from './components/OwnersView.tsx';
import {PatientsView} from './components/PatientsView.tsx';
import {PharmacyView} from './components/PharmacyView.tsx';
import {PetAvatar} from './components/PetAvatar.tsx';
import {
  PrintPreviewModal,
  type PrintDocumentTarget,
} from './components/PrintPreviewModal.tsx';
import type {
  Appointment,
  AppointmentStatus,
  ClinicState,
  InvoiceStatus,
  LabTestStatus,
  MedicationCategory,
  Owner,
  Pet,
  PetSpecies,
  PrescriptionItem,
  Vaccination,
} from './types/clinic.ts';

type WorkspaceRole = 'doctor' | 'owner';

const DOCTOR_NAV: {
  id: DoctorTab;
  label: string;
  icon: typeof LayoutDashboard;
}[] = [
  {id: 'overview', label: 'Обзор смены', icon: LayoutDashboard},
  {id: 'patients', label: 'Пациенты и карты', icon: PawPrint},
  {id: 'appointments', label: 'Запись и расписание', icon: Calendar},
  {id: 'inpatient', label: 'Стационар и процедуры', icon: BedDouble},
  {id: 'lab', label: 'Лаборатория и анализы', icon: FlaskConical},
  {id: 'pharmacy', label: 'Аптека и склад', icon: Package},
  {id: 'owners', label: 'Владельцы и счета', icon: Users},
];

const OWNER_NAV: {
  id: OwnerSection;
  label: string;
  icon: typeof PawPrint;
}[] = [
  {id: 'pets', label: 'Мои питомцы', icon: PawPrint},
  {id: 'history', label: 'История болезни', icon: FileText},
  {id: 'preventive', label: 'Прививки и обработки', icon: Syringe},
  {id: 'appointments', label: 'Мои записи', icon: CalendarPlus},
  {id: 'billing', label: 'Назначения и чеки', icon: Receipt},
];

export default function App() {
  const [state, setState] = useState<ClinicState | null>(null);
  const [loading, setLoading] = useState(true);
  const [loadError, setLoadError] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);

  const [role, setRole] = useState<WorkspaceRole>('doctor');
  const [doctorTab, setDoctorTab] = useState<DoctorTab>('overview');
  const [ownerSection, setOwnerSection] = useState<OwnerSection>('pets');
  const [selectedPetId, setSelectedPetId] = useState<string | null>(null);
  const [activeOwnerId, setActiveOwnerId] = useState<string>('own-1');
  const [mobileMenuOpen, setMobileMenuOpen] = useState(false);

  const [appointmentModalPetId, setAppointmentModalPetId] = useState<
    string | null | undefined
  >(undefined);
  const [showPatientModal, setShowPatientModal] = useState(false);
  const [showOwnerModal, setShowOwnerModal] = useState(false);
  const [showMedicationModal, setShowMedicationModal] = useState(false);
  const [showResetConfirm, setShowResetConfirm] = useState(false);
  const [printTarget, setPrintTarget] = useState<PrintDocumentTarget | null>(
    null,
  );
  const [globalSearch, setGlobalSearch] = useState('');
  const [searchOpen, setSearchOpen] = useState(false);

  const pendingMutationsRef = useRef<Set<string>>(new Set());
  const [pendingKeys, setPendingKeys] = useState<Set<string>>(() => new Set());
  const fetchingStateRef = useRef(false);

  const startPending = useCallback((key: string): boolean => {
    if (pendingMutationsRef.current.has(key)) {
      return false;
    }
    pendingMutationsRef.current.add(key);
    setPendingKeys((prev) => {
      const next = new Set(prev);
      next.add(key);
      return next;
    });
    return true;
  }, []);

  const finishPending = useCallback((key: string) => {
    pendingMutationsRef.current.delete(key);
    setPendingKeys((prev) => {
      if (!prev.has(key)) return prev;
      const next = new Set(prev);
      next.delete(key);
      return next;
    });
  }, []);

  const extractPendingIds = useCallback(
    (prefix: string): Set<string> => {
      const ids = new Set<string>();
      for (const key of pendingKeys) {
        if (key.startsWith(prefix)) {
          ids.add(key.slice(prefix.length));
        }
      }
      return ids;
    },
    [pendingKeys],
  );

  const pendingAppointmentIds = useMemo(
    () => extractPendingIds('appointment-status:'),
    [extractPendingIds],
  );
  const pendingPetIds = useMemo(
    () => extractPendingIds('pet-update:'),
    [extractPendingIds],
  );
  const pendingMedicationIds = useMemo(
    () => extractPendingIds('med-stock:'),
    [extractPendingIds],
  );
  const pendingLabIds = useMemo(
    () => extractPendingIds('lab-update:'),
    [extractPendingIds],
  );
  const pendingTaskIds = useMemo(
    () => extractPendingIds('inpatient-toggle:'),
    [extractPendingIds],
  );
  const pendingInvoiceIds = useMemo(
    () => extractPendingIds('invoice-status:'),
    [extractPendingIds],
  );
  const resetting = pendingKeys.has('clinic:reset');

  const fetchState = useCallback(async () => {
    if (fetchingStateRef.current) return;
    fetchingStateRef.current = true;
    setLoading(true);
    setLoadError(null);
    try {
      const result = await requestClinicApi<ClinicState>(
        '/api/clinic/state',
        undefined,
        'Не удалось загрузить данные клиники',
      );
      if (!result.ok) {
        setLoadError(result.error);
      } else {
        setState(result.data);
      }
    } finally {
      fetchingStateRef.current = false;
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    fetchState();
  }, [fetchState]);

  const runMutation = async (
    url: string,
    options: RequestInit,
    fallbackError: string,
    extractState: (data: unknown) => ClinicState = (data) =>
      (data as {state: ClinicState}).state,
    lockKey?: string,
  ): Promise<boolean> => {
    if (lockKey && !startPending(lockKey)) {
      return false;
    }
    try {
      setActionError(null);
      const result = await requestClinicApi<unknown>(url, options, fallbackError);
      if (!result.ok) {
        setActionError(result.error);
        return false;
      }
      setState(extractState(result.data));
      return true;
    } finally {
      if (lockKey) {
        finishPending(lockKey);
      }
    }
  };

  const runFormMutation = async <T extends {state: ClinicState}>(
    url: string,
    payload: unknown,
    fallbackError: string,
    onSuccess?: (data: T) => void,
    lockKey?: string,
  ): Promise<string | null> => {
    if (lockKey && !startPending(lockKey)) {
      return 'Запрос уже выполняется. Подождите завершения.';
    }
    try {
      setActionError(null);
      const result = await requestClinicApi<T>(
        url,
        {
          method: 'POST',
          headers: {'Content-Type': 'application/json'},
          body: JSON.stringify(payload),
        },
        fallbackError,
      );
      if (!result.ok) return result.error;
      setState(result.data.state);
      onSuccess?.(result.data);
      return null;
    } finally {
      if (lockKey) {
        finishPending(lockKey);
      }
    }
  };

  const handleResetDemo = async () => {
    if (!state) return;
    const ok = await runMutation(
      '/api/clinic/reset',
      {method: 'POST'},
      'Не удалось сбросить базу данных',
      (data) => data as ClinicState,
      'clinic:reset',
    );
    if (ok) {
      setSelectedPetId(null);
      setShowResetConfirm(false);
    }
  };

  const handleBookAppointment = async (payload: {
    petId: string;
    veterinarianId: string;
    date: string;
    timeSlot: string;
    serviceType: Appointment['serviceType'];
    reason: string;
    notes?: string;
  }): Promise<string | null> => {
    return runFormMutation(
      '/api/appointments',
      payload,
      'Ошибка создания записи',
      undefined,
      'appointment:create',
    );
  };

  const handleUpdateAppointmentStatus = async (
    id: string,
    status: AppointmentStatus,
  ) => {
    await runMutation(
      `/api/appointments/${id}/status`,
      {
        method: 'PATCH',
        headers: {'Content-Type': 'application/json'},
        body: JSON.stringify({status}),
      },
      'Не удалось обновить статус записи',
      undefined,
      `appointment-status:${id}`,
    );
  };

  const handleCreatePatient = async (payload: {
    ownerId: string;
    name: string;
    species: PetSpecies;
    breed: string;
    color: string;
    gender: 'Самец' | 'Самка';
    sterilized: boolean;
    birthDate: string;
    weightKg: number;
    bloodType: string;
    microchipNumber: string;
    allergies: string;
    diet: string;
    status: Pet['status'];
  }): Promise<string | null> => {
    return runFormMutation<{pet: Pet; state: ClinicState}>(
      '/api/patients',
      payload,
      'Ошибка регистрации пациента',
      (data) => {
        setSelectedPetId(data.pet.id);
        setRole('doctor');
        setDoctorTab('patients');
      },
      'patient:create',
    );
  };

  const handleUpdatePetDetails = async (
    petId: string,
    payload: Partial<
      Pick<Pet, 'status' | 'weightKg' | 'allergies' | 'diet' | 'cageNumber'>
    >,
  ): Promise<boolean> => {
    return runMutation(
      `/api/patients/${petId}`,
      {
        method: 'PATCH',
        headers: {'Content-Type': 'application/json'},
        body: JSON.stringify(payload),
      },
      'Не удалось обновить данные пациента',
      undefined,
      `pet-update:${petId}`,
    );
  };

  const handleAddMedicalRecord = async (payload: {
    petId: string;
    veterinarianId: string;
    complaints: string;
    diagnosis: string;
    temperatureC?: number;
    weightKg?: number;
    heartRateBpm?: number;
    treatmentPlan: string;
    prescriptions: PrescriptionItem[];
    createInvoice?: boolean;
    consultationFeeRub?: number;
  }): Promise<string | null> => {
    return runFormMutation(
      '/api/medical-records',
      payload,
      'Ошибка сохранения осмотра',
      undefined,
      `medical-record:create:${payload.petId}`,
    );
  };

  const handleAddVaccination = async (payload: {
    petId: string;
    kind: Vaccination['kind'];
    vaccineName: string;
    administeredDate: string;
    nextDueDate: string;
    batchNumber: string;
    veterinarianId: string;
  }): Promise<string | null> => {
    return runFormMutation(
      '/api/vaccinations',
      payload,
      'Ошибка сохранения прививки',
      undefined,
      `vaccination:create:${payload.petId}`,
    );
  };

  const handleCreateOwner = async (payload: {
    fullName: string;
    phone: string;
    email: string;
    address: string;
    loyaltyTier: Owner['loyaltyTier'];
  }): Promise<string | null> => {
    return runFormMutation(
      '/api/owners',
      payload,
      'Ошибка добавления владельца',
      undefined,
      'owner:create',
    );
  };

  const handleCreateMedication = async (payload: {
    name: string;
    activeIngredient: string;
    manufacturer: string;
    category: MedicationCategory;
    dosageForm: string;
    unit: string;
    stockQty: number;
    minThreshold: number;
    storageCondition: string;
    batchNumber: string;
    prescriptionRequired: boolean;
    expiryDate: string;
    unitPriceRub: number;
  }): Promise<string | null> => {
    return runFormMutation(
      '/api/medications',
      payload,
      'Ошибка добавления препарата',
      undefined,
      'medication:create',
    );
  };

  const handleAdjustMedicationStock = async (
    medicationId: string,
    delta: number,
  ) => {
    await runMutation(
      `/api/medications/${medicationId}/stock`,
      {
        method: 'PATCH',
        headers: {'Content-Type': 'application/json'},
        body: JSON.stringify({delta}),
      },
      'Не удалось изменить остаток препарата',
      undefined,
      `med-stock:${medicationId}`,
    );
  };

  const handleOrderLabTest = async (payload: {
    petId: string;
    veterinarianId: string;
    testType: string;
    sampleType: string;
  }): Promise<string | null> => {
    return runFormMutation(
      '/api/lab-tests',
      payload,
      'Ошибка создания заказа',
      undefined,
      'lab-test:create',
    );
  };

  const handleUpdateLabTest = async (
    id: string,
    payload: {
      status?: LabTestStatus;
      resultSummary?: string;
      isAbnormal?: boolean;
    },
  ): Promise<boolean> => {
    return runMutation(
      `/api/lab-tests/${id}`,
      {
        method: 'PATCH',
        headers: {'Content-Type': 'application/json'},
        body: JSON.stringify(payload),
      },
      'Не удалось обновить лабораторное исследование',
      undefined,
      `lab-update:${id}`,
    );
  };

  const handleToggleInpatientTask = async (taskId: string) => {
    await runMutation(
      `/api/inpatient-tasks/${taskId}/toggle`,
      {method: 'PATCH'},
      'Не удалось обновить статус процедуры',
      undefined,
      `inpatient-toggle:${taskId}`,
    );
  };

  const handleAddInpatientTask = async (payload: {
    petId: string;
    time: string;
    procedure: string;
    notes: string;
  }): Promise<string | null> => {
    return runFormMutation(
      '/api/inpatient-tasks',
      payload,
      'Ошибка добавления процедуры',
      undefined,
      'inpatient-task:create',
    );
  };

  const handleCreateInvoice = async (payload: {
    ownerId: string;
    petId: string;
    title: string;
    amountRub: number;
  }): Promise<string | null> => {
    return runFormMutation(
      '/api/invoices',
      payload,
      'Не удалось выставить счет',
      undefined,
      'invoice:create',
    );
  };

  const handleUpdateInvoiceStatus = async (
    id: string,
    status: InvoiceStatus,
  ) => {
    await runMutation(
      `/api/invoices/${id}/status`,
      {
        method: 'PATCH',
        headers: {'Content-Type': 'application/json'},
        body: JSON.stringify({status}),
      },
      'Не удалось обновить статус счета',
      undefined,
      `invoice-status:${id}`,
    );
  };

  const openPetRecord = (petId: string) => {
    setRole('doctor');
    setDoctorTab('patients');
    setSelectedPetId(petId);
    setMobileMenuOpen(false);
  };

  const breadcrumbText = (() => {
    if (role === 'owner') {
      const ownerName =
        state?.owners.find((o) => o.id === activeOwnerId)?.fullName ??
        'Владелец';
      const secLabel =
        OWNER_NAV.find((s) => s.id === ownerSection)?.label ?? 'Мои питомцы';
      return `ВетМед · Кабинет владельца / ${ownerName} / ${secLabel}`;
    }
    const tabLabel =
      DOCTOR_NAV.find((t) => t.id === doctorTab)?.label ?? 'Обзор смены';
    if (doctorTab === 'patients' && selectedPetId && state) {
      const petName = state.pets.find((p) => p.id === selectedPetId)?.name;
      if (petName) return `ВетМед / Пациенты / ${petName}`;
    }
    return `ВетМед / ${tabLabel}`;
  })();

  const primaryDoctor = state?.veterinarians[0];
  const currentOwner = state?.owners.find((o) => o.id === activeOwnerId);

  const quickResults = useMemo(() => {
    const q = globalSearch.trim().toLowerCase();
    if (!q || !state) return {pets: [], owners: [], meds: []};
    return {
      pets: state.pets
        .filter(
          (p) =>
            p.name.toLowerCase().includes(q) ||
            p.breed.toLowerCase().includes(q) ||
            p.microchipNumber.toLowerCase().includes(q),
        )
        .slice(0, 4),
      owners: state.owners
        .filter(
          (o) =>
            o.fullName.toLowerCase().includes(q) ||
            o.phone.toLowerCase().includes(q),
        )
        .slice(0, 3),
      meds: state.medications
        .filter(
          (m) =>
            m.name.toLowerCase().includes(q) ||
            m.activeIngredient.toLowerCase().includes(q),
        )
        .slice(0, 3),
    };
  }, [globalSearch, state]);

  const hasQuickMatches =
    quickResults.pets.length > 0 ||
    quickResults.owners.length > 0 ||
    quickResults.meds.length > 0;

  const sidebarContent = (
    <div className="flex flex-col h-full bg-slate-900 text-slate-100 border-r border-slate-800">
      <div className="h-16 px-6 flex items-center justify-between border-b border-slate-800">
        <span className="text-lg font-bold tracking-tight text-white whitespace-nowrap">
          ВетМед
        </span>
        <button
          type="button"
          onClick={() => setMobileMenuOpen(false)}
          className="lg:hidden p-1.5 text-slate-400 hover:text-white"
          aria-label="Закрыть меню"
        >
          <X size={18} />
        </button>
      </div>

      <div className="p-4 border-b border-slate-800 space-y-2">
        <div className="px-2 text-xs font-medium text-slate-400">
          Переключение роли
        </div>
        <div className="grid grid-cols-1 gap-1.5">
          <button
            type="button"
            onClick={() => {
              setRole('doctor');
              setMobileMenuOpen(false);
            }}
            className={`w-full flex items-center gap-2.5 px-3 py-2 text-xs font-medium rounded-lg transition-colors whitespace-nowrap ${
              role === 'doctor'
                ? 'bg-teal-600 text-white'
                : 'text-slate-300 hover:bg-slate-800 hover:text-white'
            }`}
          >
            <Stethoscope size={15} />
            Рабочее место врача
          </button>
          <button
            type="button"
            onClick={() => {
              setRole('owner');
              setMobileMenuOpen(false);
            }}
            className={`w-full flex items-center gap-2.5 px-3 py-2 text-xs font-medium rounded-lg transition-colors whitespace-nowrap ${
              role === 'owner'
                ? 'bg-teal-600 text-white'
                : 'text-slate-300 hover:bg-slate-800 hover:text-white'
            }`}
          >
            <UserCheck size={15} />
            Кабинет владельца
          </button>
        </div>
      </div>

      <nav className="flex-1 p-4 space-y-1 overflow-y-auto">
        {role === 'doctor' ? (
          <>
            <div className="px-2 text-xs font-medium text-slate-400 mb-2">
              Отделения и модули
            </div>
            {DOCTOR_NAV.map((item) => {
              const Icon = item.icon;
              const isActive = doctorTab === item.id;
              return (
                <button
                  key={item.id}
                  type="button"
                  onClick={() => {
                    setDoctorTab(item.id);
                    if (item.id !== 'patients') setSelectedPetId(null);
                    setMobileMenuOpen(false);
                  }}
                  className={`w-full flex items-center gap-2.5 px-3 py-2.5 text-sm font-medium rounded-lg transition-colors whitespace-nowrap ${
                    isActive
                      ? 'bg-slate-800 text-white'
                      : 'text-slate-300 hover:text-white hover:bg-slate-800/60'
                  }`}
                >
                  <Icon
                    size={16}
                    className={isActive ? 'text-teal-400' : 'text-slate-400'}
                  />
                  {item.label}
                </button>
              );
            })}
          </>
        ) : (
          <>
            <div className="px-2 text-xs font-medium text-slate-400 mb-2">
              Личный кабинет
            </div>
            {OWNER_NAV.map((item) => {
              const Icon = item.icon;
              const isActive = ownerSection === item.id;
              return (
                <button
                  key={item.id}
                  type="button"
                  onClick={() => {
                    setOwnerSection(item.id);
                    setMobileMenuOpen(false);
                  }}
                  className={`w-full flex items-center gap-2.5 px-3 py-2.5 text-sm font-medium rounded-lg transition-colors whitespace-nowrap ${
                    isActive
                      ? 'bg-slate-800 text-white'
                      : 'text-slate-300 hover:text-white hover:bg-slate-800/60'
                  }`}
                >
                  <Icon
                    size={16}
                    className={isActive ? 'text-teal-400' : 'text-slate-400'}
                  />
                  {item.label}
                </button>
              );
            })}

            {state && (
              <div className="pt-4 mt-4 border-t border-slate-800 px-2 space-y-2">
                <div className="text-xs text-slate-400">Питомцы профиля</div>
                <div className="space-y-1.5">
                  {state.pets
                    .filter((p) => p.ownerId === activeOwnerId)
                    .map((pet) => (
                      <button
                        key={pet.id}
                        type="button"
                        onClick={() => {
                          setOwnerSection('pets');
                          setMobileMenuOpen(false);
                        }}
                        className="w-full text-left px-2.5 py-1.5 rounded-md bg-slate-800/70 hover:bg-slate-800 text-xs text-slate-200 flex items-center justify-between"
                      >
                        <span className="truncate font-medium">{pet.name}</span>
                        <span className="text-slate-400 text-[11px] shrink-0">
                          {pet.species}
                        </span>
                      </button>
                    ))}
                </div>
              </div>
            )}
          </>
        )}
      </nav>

      <div className="p-4 border-t border-slate-800 space-y-3">
        {role === 'doctor' && primaryDoctor && (
          <div className="flex items-center gap-3">
            <PetAvatar
              src={primaryDoctor.avatarUrl}
              alt={primaryDoctor.fullName}
              size="sm"
              variant="doctor"
            />
            <div className="min-w-0">
              <div className="text-xs font-semibold text-white truncate">
                {primaryDoctor.fullName}
              </div>
              <div className="text-xs text-slate-400 truncate">
                {primaryDoctor.cabinet}
              </div>
            </div>
          </div>
        )}

        {role === 'owner' && currentOwner && (
          <div className="px-1">
            <div className="text-xs font-semibold text-white truncate">
              {currentOwner.fullName}
            </div>
            <div className="text-xs text-slate-400 truncate">
              {currentOwner.loyaltyTier}
            </div>
          </div>
        )}

        <button
          type="button"
          onClick={() => {
            if (!resetting && state) setShowResetConfirm(true);
          }}
          disabled={resetting || !state}
          className="w-full inline-flex items-center justify-center gap-1.5 px-3 py-1.5 text-xs font-medium text-slate-300 border border-slate-700 rounded-lg hover:bg-slate-800 hover:text-white disabled:opacity-50 transition-colors"
        >
          <RotateCcw size={13} />
          {resetting ? 'Сброс базы...' : 'Сбросить базу данных'}
        </button>
      </div>
    </div>
  );

  return (
    <>
      <div
        className={`min-h-screen flex bg-[#F4F7F9] text-slate-900 ${
          printTarget ? 'print:hidden' : ''
        }`}
      >
        <aside className="hidden lg:block w-64 shrink-0 sticky top-0 h-screen">
          {sidebarContent}
        </aside>

        {mobileMenuOpen && (
          <div className="fixed inset-0 z-50 lg:hidden flex">
            <div className="w-64 h-full">{sidebarContent}</div>
            <div
              className="flex-1 bg-slate-900/50"
              onClick={() => setMobileMenuOpen(false)}
            />
          </div>
        )}

        <div className="flex-1 flex flex-col min-w-0">
          <header className="h-16 bg-white border-b border-slate-200 px-6 flex items-center justify-between gap-8 sticky top-0 z-30">
            <div className="flex items-center gap-3 min-w-0">
              <button
                type="button"
                onClick={() => setMobileMenuOpen(true)}
                className="lg:hidden p-2 -ml-2 text-slate-600 hover:text-slate-900"
                aria-label="Открыть навигацию"
              >
                <Menu size={20} />
              </button>
              <div className="text-sm font-medium text-slate-700 truncate">
                {breadcrumbText}
              </div>
            </div>

            <div className="hidden md:block relative flex-1 max-w-sm">
              <Search
                size={15}
                className="absolute left-3 top-1/2 -translate-y-1/2 text-slate-400 pointer-events-none"
              />
              <input
                type="text"
                value={globalSearch}
                onFocus={() => setSearchOpen(true)}
                onBlur={() => setTimeout(() => setSearchOpen(false), 160)}
                onChange={(e) => {
                  setGlobalSearch(e.target.value);
                  setSearchOpen(true);
                }}
                placeholder="Быстрый поиск: питомец, чип, владелец..."
                className="w-full h-9 pl-9 pr-3 rounded-lg border border-slate-200 bg-slate-50 text-xs text-slate-900 focus:bg-white focus:outline-none focus:border-teal-700 transition-colors"
              />

              {searchOpen && globalSearch.trim().length > 0 && (
                <div className="absolute left-0 right-0 top-11 bg-white border border-slate-200 rounded-xl shadow-lg py-2 z-40 max-h-80 overflow-y-auto">
                  {!hasQuickMatches ? (
                    <div className="px-4 py-3 text-xs text-slate-500">
                      Совпадений не найдено
                    </div>
                  ) : (
                    <div className="divide-y divide-slate-100 text-xs">
                      {quickResults.pets.length > 0 && (
                        <div className="py-1">
                          <div className="px-3 py-1 text-[11px] font-medium text-slate-400">
                            Пациенты
                          </div>
                          {quickResults.pets.map((pet) => (
                            <button
                              key={pet.id}
                              type="button"
                              onMouseDown={() => {
                                openPetRecord(pet.id);
                                setGlobalSearch('');
                                setSearchOpen(false);
                              }}
                              className="w-full px-3 py-1.5 text-left hover:bg-slate-50 flex items-center justify-between gap-2"
                            >
                              <span className="font-medium text-slate-900">
                                {pet.name} ({pet.species})
                              </span>
                              <span className="font-mono text-[11px] text-slate-400 tabular-nums">
                                {pet.microchipNumber}
                              </span>
                            </button>
                          ))}
                        </div>
                      )}
                      {quickResults.owners.length > 0 && (
                        <div className="py-1">
                          <div className="px-3 py-1 text-[11px] font-medium text-slate-400">
                            Владельцы
                          </div>
                          {quickResults.owners.map((owner) => (
                            <button
                              key={owner.id}
                              type="button"
                              onMouseDown={() => {
                                setActiveOwnerId(owner.id);
                                setRole('owner');
                                setOwnerSection('pets');
                                setGlobalSearch('');
                                setSearchOpen(false);
                              }}
                              className="w-full px-3 py-1.5 text-left hover:bg-slate-50 flex items-center justify-between gap-2"
                            >
                              <span className="font-medium text-slate-900">
                                {owner.fullName}
                              </span>
                              <span className="text-[11px] text-slate-500 tabular-nums">
                                {owner.phone}
                              </span>
                            </button>
                          ))}
                        </div>
                      )}
                      {quickResults.meds.length > 0 && (
                        <div className="py-1">
                          <div className="px-3 py-1 text-[11px] font-medium text-slate-400">
                            Аптека
                          </div>
                          {quickResults.meds.map((med) => (
                            <button
                              key={med.id}
                              type="button"
                              onMouseDown={() => {
                                setRole('doctor');
                                setDoctorTab('pharmacy');
                                setGlobalSearch('');
                                setSearchOpen(false);
                              }}
                              className="w-full px-3 py-1.5 text-left hover:bg-slate-50 flex items-center justify-between gap-2"
                            >
                              <span className="font-medium text-slate-900">
                                {med.name}
                              </span>
                              <span className="font-mono text-[11px] text-slate-500 tabular-nums">
                                {med.stockQty} {med.unit}
                              </span>
                            </button>
                          ))}
                        </div>
                      )}
                    </div>
                  )}
                </div>
              )}
            </div>

            <div className="shrink-0">
              <button
                type="button"
                onClick={() => setAppointmentModalPetId(null)}
                disabled={!state || state.pets.length === 0}
                className="px-4 py-2 text-xs font-medium text-white bg-teal-700 rounded-lg hover:bg-teal-800 disabled:opacity-50 transition-colors whitespace-nowrap shrink-0"
              >
                Записать на прием
              </button>
            </div>
          </header>

        <main className="flex-1 p-6 lg:p-8 max-w-7xl w-full mx-auto">
          {loading && !state && (
            <div className="space-y-4">
              <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
                {[0, 1, 2, 3].map((i) => (
                  <div
                    key={i}
                    className="h-24 bg-white border border-slate-200 rounded-xl animate-pulse"
                  />
                ))}
              </div>
              <div className="h-72 bg-white border border-slate-200 rounded-xl animate-pulse" />
            </div>
          )}

          {loadError && (
            <div className="bg-white border border-red-200 rounded-xl p-6 text-sm text-red-700 flex items-center justify-between gap-4">
              <span>{loadError}</span>
              <button
                type="button"
                disabled={loading}
                onClick={fetchState}
                className="px-3.5 py-2 text-xs font-medium text-white bg-red-700 rounded-lg hover:bg-red-800 disabled:opacity-50"
              >
                Повторить
              </button>
            </div>
          )}

          {state && role === 'doctor' && doctorTab === 'overview' && (
            <OverviewView
              state={state}
              pendingAppointmentIds={pendingAppointmentIds}
              onSelectPet={openPetRecord}
              onNavigate={(tab) => setDoctorTab(tab)}
              onUpdateAppointmentStatus={handleUpdateAppointmentStatus}
              onOpenNewAppointment={() => setAppointmentModalPetId(null)}
            />
          )}

          {state && role === 'doctor' && doctorTab === 'patients' && (
            <PatientsView
              state={state}
              pendingPetIds={pendingPetIds}
              selectedPetId={selectedPetId}
              onSelectPet={setSelectedPetId}
              onOpenNewPatient={() => setShowPatientModal(true)}
              onOpenNewAppointment={(petId) =>
                setAppointmentModalPetId(petId ?? null)
              }
              onAddMedicalRecord={handleAddMedicalRecord}
              onAddVaccination={handleAddVaccination}
              onUpdatePetDetails={handleUpdatePetDetails}
              onPrintExtract={(petId) =>
                setPrintTarget({kind: 'pet-extract', petId})
              }
            />
          )}

          {state && role === 'doctor' && doctorTab === 'appointments' && (
            <AppointmentsView
              state={state}
              pendingAppointmentIds={pendingAppointmentIds}
              onOpenNewAppointment={() => setAppointmentModalPetId(null)}
              onUpdateStatus={handleUpdateAppointmentStatus}
              onSelectPet={openPetRecord}
            />
          )}

          {state && role === 'doctor' && doctorTab === 'inpatient' && (
            <InpatientView
              state={state}
              pendingTaskIds={pendingTaskIds}
              onToggleTask={handleToggleInpatientTask}
              onAddTask={handleAddInpatientTask}
              onSelectPet={openPetRecord}
            />
          )}

          {state && role === 'doctor' && doctorTab === 'lab' && (
            <LabView
              state={state}
              pendingLabIds={pendingLabIds}
              onOrderLabTest={handleOrderLabTest}
              onUpdateLabTest={handleUpdateLabTest}
              onSelectPet={openPetRecord}
            />
          )}

          {state && role === 'doctor' && doctorTab === 'pharmacy' && (
            <PharmacyView
              state={state}
              pendingMedicationIds={pendingMedicationIds}
              onAdjustStock={handleAdjustMedicationStock}
              onOpenNewMedication={() => setShowMedicationModal(true)}
            />
          )}

          {state && role === 'doctor' && doctorTab === 'owners' && (
            <OwnersView
              state={state}
              pendingInvoiceIds={pendingInvoiceIds}
              onOpenNewOwner={() => setShowOwnerModal(true)}
              onSelectPet={openPetRecord}
              onOpenOwnerPortal={(ownerId) => {
                setActiveOwnerId(ownerId);
                setRole('owner');
                setOwnerSection('pets');
              }}
              onCreateInvoice={handleCreateInvoice}
              onUpdateInvoiceStatus={handleUpdateInvoiceStatus}
              onPrintInvoice={(invoiceId) =>
                setPrintTarget({kind: 'invoice', invoiceId})
              }
            />
          )}

          {state && role === 'owner' && (
            <OwnerPortalView
              state={state}
              activeOwnerId={activeOwnerId}
              activeSection={ownerSection}
              pendingAppointmentIds={pendingAppointmentIds}
              pendingInvoiceIds={pendingInvoiceIds}
              onChangeOwner={setActiveOwnerId}
              onBookAppointment={(petId) =>
                setAppointmentModalPetId(petId ?? null)
              }
              onCancelAppointment={handleUpdateAppointmentStatus}
              onPayInvoice={handleUpdateInvoiceStatus}
            />
          )}
        </main>
      </div>

      {state && appointmentModalPetId !== undefined && (
        <AppointmentModal
          pets={
            role === 'owner'
              ? state.pets.filter((p) => p.ownerId === activeOwnerId)
              : state.pets
          }
          owners={state.owners}
          veterinarians={state.veterinarians}
          appointments={state.appointments}
          defaultPetId={appointmentModalPetId ?? undefined}
          onClose={() => setAppointmentModalPetId(undefined)}
          onSubmit={handleBookAppointment}
        />
      )}

      {state && showPatientModal && (
        <PatientModal
          owners={state.owners}
          onClose={() => setShowPatientModal(false)}
          onSubmit={handleCreatePatient}
        />
      )}

      {showOwnerModal && (
        <OwnerModal
          onClose={() => setShowOwnerModal(false)}
          onSubmit={handleCreateOwner}
        />
      )}

      {showMedicationModal && (
        <MedicationModal
          onClose={() => setShowMedicationModal(false)}
          onSubmit={handleCreateMedication}
        />
      )}

      {showResetConfirm && (
        <div
          className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/50 p-4 print:hidden"
          role="dialog"
          aria-modal="true"
          aria-label="Подтверждение сброса базы данных"
        >
          <div className="w-full max-w-md rounded-xl bg-white border border-slate-200 shadow-xl overflow-hidden">
            <div className="flex items-center justify-between px-6 py-4 border-b border-slate-200">
              <h2 className="text-base font-semibold text-slate-900">
                Сбросить базу данных?
              </h2>
              <button
                type="button"
                disabled={resetting}
                onClick={() => {
                  if (!resetting) setShowResetConfirm(false);
                }}
                className="p-2 rounded-lg text-slate-500 hover:text-slate-900 hover:bg-slate-100 disabled:opacity-50 transition-colors"
                aria-label="Закрыть окно"
              >
                <X size={18} />
              </button>
            </div>
            <div className="p-6 space-y-4">
              <p className="text-sm text-slate-600 leading-relaxed">
                Все добавленные владельцы, пациенты, приёмы, осмотры, анализы, счета и изменения остатков аптеки будут заменены исходными демонстрационными данными.
              </p>
              <div className="flex items-center justify-end gap-3 pt-2">
                <button
                  type="button"
                  disabled={resetting}
                  onClick={() => setShowResetConfirm(false)}
                  className="px-4 py-2 text-sm font-medium text-slate-700 rounded-lg border border-slate-200 hover:bg-slate-50 disabled:opacity-50 transition-colors"
                >
                  Отмена
                </button>
                <button
                  type="button"
                  disabled={resetting || !state}
                  onClick={handleResetDemo}
                  className="px-4 py-2 text-sm font-medium text-white bg-red-700 rounded-lg hover:bg-red-800 disabled:opacity-50 transition-colors"
                >
                  {resetting ? 'Сброс...' : 'Подтвердить сброс'}
                </button>
              </div>
            </div>
          </div>
        </div>
      )}
    </div>

      {actionError && (
        <div
          role="alert"
          className="fixed bottom-5 right-5 z-50 max-w-md w-[calc(100%-2.5rem)] bg-white border border-red-200 rounded-xl shadow-lg p-4 text-sm text-red-700 flex items-start justify-between gap-3 print:hidden"
        >
          <div className="flex items-start gap-2.5 min-w-0">
            <AlertCircle size={18} className="shrink-0 mt-0.5 text-red-600" />
            <span className="break-words">{actionError}</span>
          </div>
          <button
            type="button"
            onClick={() => setActionError(null)}
            className="p-1 text-red-400 hover:text-red-700 rounded-md shrink-0"
            aria-label="Закрыть уведомление об ошибке"
          >
            <X size={16} />
          </button>
        </div>
      )}

      {state && printTarget && (
        <PrintPreviewModal
          target={printTarget}
          state={state}
          onClose={() => setPrintTarget(null)}
        />
      )}
    </>
  );
}
