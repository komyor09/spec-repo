import {AlertTriangle, CheckCircle2, Clock, FlaskConical, Plus} from 'lucide-react';
import {useEffect, useMemo, useRef, useState, type FormEvent} from 'react';
import type {ClinicState, LabTestStatus} from '../types/clinic.ts';

export function LabView({
  state,
  pendingLabIds,
  onOrderLabTest,
  onUpdateLabTest,
  onSelectPet,
}: {
  state: ClinicState;
  pendingLabIds: Set<string>;
  onOrderLabTest: (payload: {
    petId: string;
    veterinarianId: string;
    testType: string;
    sampleType: string;
  }) => Promise<string | null>;
  onUpdateLabTest: (
    id: string,
    payload: {
      status?: LabTestStatus;
      resultSummary?: string;
      isAbnormal?: boolean;
    },
  ) => Promise<boolean>;
  onSelectPet: (petId: string) => void;
}) {
  const [statusFilter, setStatusFilter] = useState<'Все' | LabTestStatus>('Все');
  const [showOrderForm, setShowOrderForm] = useState(false);

  const [petId, setPetId] = useState(state.pets[0]?.id || '');
  const [veterinarianId, setVeterinarianId] = useState(
    state.veterinarians[0]?.id || '',
  );
  const [testType, setTestType] = useState(
    'Общий клинический анализ крови (ОАК)',
  );
  const [sampleType, setSampleType] = useState('Венозная кровь (ЭДТА)');

  const [editingId, setEditingId] = useState<string | null>(null);
  const [draftResult, setDraftResult] = useState('');
  const [draftAbnormal, setDraftAbnormal] = useState(false);
  const [orderError, setOrderError] = useState<string | null>(null);
  const [ordering, setOrdering] = useState(false);
  const orderingRef = useRef(false);

  useEffect(() => {
    if (state.pets.length === 0) {
      if (petId !== '') setPetId('');
      return;
    }
    if (!state.pets.some((p) => p.id === petId)) {
      setPetId(state.pets[0].id);
    }
  }, [state.pets, petId]);

  const filtered = useMemo(() => {
    if (statusFilter === 'Все') return state.labTests;
    return state.labTests.filter((t) => t.status === statusFilter);
  }, [state.labTests, statusFilter]);

  const handleOrder = async (e: FormEvent) => {
    e.preventDefault();
    if (orderingRef.current) return;
    if (!petId) {
      setOrderError('Выберите пациента для исследования.');
      return;
    }
    if (!testType.trim()) {
      setOrderError('Укажите вид анализа или диагностики.');
      return;
    }
    orderingRef.current = true;
    setOrdering(true);
    setOrderError(null);
    try {
      const err = await onOrderLabTest({
        petId,
        veterinarianId,
        testType: testType.trim(),
        sampleType: sampleType.trim(),
      });
      if (err) {
        setOrderError(err);
        return;
      }
      setShowOrderForm(false);
    } finally {
      orderingRef.current = false;
      setOrdering(false);
    }
  };

  return (
    <div className="space-y-5">
      <div className="flex flex-wrap items-center justify-between gap-4">
        <div className="flex items-center gap-1 p-1 bg-slate-200/70 rounded-lg">
          {(['Все', 'Назначен', 'В работе', 'Готово'] as const).map((st) => (
            <button
              key={st}
              type="button"
              onClick={() => setStatusFilter(st)}
              className={`px-3 py-1.5 text-xs font-medium rounded-md transition-colors whitespace-nowrap shrink-0 ${
                statusFilter === st
                  ? 'bg-white text-slate-900 shadow-sm'
                  : 'text-slate-600 hover:text-slate-900'
              }`}
            >
              {st}
            </button>
          ))}
        </div>

        <button
          type="button"
          onClick={() => {
            setOrderError(null);
            setShowOrderForm((v) => !v);
          }}
          className="inline-flex items-center gap-2 px-4 py-2 text-xs font-medium text-white bg-teal-700 rounded-lg hover:bg-teal-800 transition-colors whitespace-nowrap shrink-0"
        >
          <Plus size={15} />
          Назначить исследование
        </button>
      </div>

      {showOrderForm && (
        <form
          onSubmit={handleOrder}
          className="bg-white border border-slate-200 rounded-xl p-5 grid grid-cols-1 md:grid-cols-12 gap-3 items-end"
        >
          {orderError && (
            <div
              role="alert"
              className="md:col-span-12 p-3 rounded-lg bg-red-50 border border-red-200 text-xs text-red-700"
            >
              {orderError}
            </div>
          )}
          <div className="md:col-span-3">
            <label className="block text-xs text-slate-500 mb-1">Пациент</label>
            <select
              value={petId}
              disabled={state.pets.length === 0}
              onChange={(e) => setPetId(e.target.value)}
              className="w-full h-9 px-3 rounded-lg border border-slate-200 bg-white text-xs disabled:bg-slate-50 disabled:text-slate-400"
            >
              {state.pets.length === 0 ? (
                <option value="">Нет доступных пациентов</option>
              ) : (
                state.pets.map((p) => (
                  <option key={p.id} value={p.id}>
                    {p.name} ({p.species})
                  </option>
                ))
              )}
            </select>
          </div>
          <div className="md:col-span-3">
            <label className="block text-xs text-slate-500 mb-1">
              Вид анализа / диагностики
            </label>
            <input
              type="text"
              value={testType}
              onChange={(e) => setTestType(e.target.value)}
              className="w-full h-9 px-3 rounded-lg border border-slate-200 bg-white text-xs"
              required
            />
          </div>
          <div className="md:col-span-2">
            <label className="block text-xs text-slate-500 mb-1">
              Биоматериал
            </label>
            <input
              type="text"
              value={sampleType}
              onChange={(e) => setSampleType(e.target.value)}
              className="w-full h-9 px-3 rounded-lg border border-slate-200 bg-white text-xs"
            />
          </div>
          <div className="md:col-span-2">
            <label className="block text-xs text-slate-500 mb-1">Врач</label>
            <select
              value={veterinarianId}
              onChange={(e) => setVeterinarianId(e.target.value)}
              className="w-full h-9 px-3 rounded-lg border border-slate-200 bg-white text-xs"
            >
              {state.veterinarians.map((v) => (
                <option key={v.id} value={v.id}>
                  {v.fullName}
                </option>
              ))}
            </select>
          </div>
          <div className="md:col-span-2">
            <button
              type="submit"
              disabled={ordering || !petId}
              className="w-full h-9 px-3 text-xs font-medium text-white bg-teal-700 rounded-lg hover:bg-teal-800 disabled:opacity-50"
            >
              {ordering ? 'Сохранение...' : 'Создать заказ'}
            </button>
          </div>
        </form>
      )}

      <div className="bg-white border border-slate-200 rounded-xl overflow-hidden">
        <div className="overflow-x-auto">
          <table className="w-full text-left border-collapse">
            <thead>
              <tr className="border-b border-slate-200 bg-slate-50 text-xs font-medium text-slate-500">
                <th className="py-3 px-4">Дата</th>
                <th className="py-3 px-4">Пациент</th>
                <th className="py-3 px-4">Исследование</th>
                <th className="py-3 px-4">Заключение / Результат</th>
                <th className="py-3 px-4">Статус</th>
                <th className="py-3 px-4 text-right">Действие</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-200 text-sm">
              {filtered.map((lab) => {
                const pet = state.pets.find((p) => p.id === lab.petId);
                const vet = state.veterinarians.find(
                  (v) => v.id === lab.veterinarianId,
                );
                const isEditing = editingId === lab.id;
                const isUpdating = pendingLabIds.has(lab.id);
                return (
                  <tr key={lab.id} className="hover:bg-slate-50 align-top">
                    <td className="py-3.5 px-4 font-mono text-xs text-slate-600 tabular-nums whitespace-nowrap">
                      {lab.orderedDate}
                    </td>
                    <td className="py-3.5 px-4 whitespace-nowrap">
                      <button
                        type="button"
                        onClick={() => pet && onSelectPet(pet.id)}
                        className="font-medium text-slate-900 hover:text-teal-700"
                      >
                        {pet?.name}
                      </button>
                      <div className="text-xs text-slate-500">
                        {vet?.fullName}
                      </div>
                    </td>
                    <td className="py-3.5 px-4">
                      <div className="font-medium text-slate-900">
                        {lab.testType}
                      </div>
                      <div className="text-xs text-slate-500">
                        {lab.sampleType}
                      </div>
                    </td>
                    <td className="py-3.5 px-4 max-w-md">
                      {isEditing ? (
                        <div className="space-y-2">
                          <textarea
                            rows={2}
                            value={draftResult}
                            onChange={(e) => setDraftResult(e.target.value)}
                            className="w-full px-2.5 py-1.5 text-xs border border-slate-300 rounded-lg"
                          />
                          <label className="inline-flex items-center gap-2 text-xs text-slate-700">
                            <input
                              type="checkbox"
                              checked={draftAbnormal}
                              onChange={(e) =>
                                setDraftAbnormal(e.target.checked)
                              }
                            />
                            Выявлены отклонения от референса
                          </label>
                          <div className="flex gap-2">
                            <button
                              type="button"
                              disabled={isUpdating}
                              onClick={async () => {
                                if (isUpdating) return;
                                const ok = await onUpdateLabTest(lab.id, {
                                  status: 'Готово',
                                  resultSummary: draftResult,
                                  isAbnormal: draftAbnormal,
                                });
                                if (ok) {
                                  setEditingId(null);
                                }
                              }}
                              className="px-2.5 py-1 text-xs font-medium text-white bg-teal-700 rounded-md hover:bg-teal-800 disabled:opacity-50"
                            >
                              {isUpdating ? 'Сохранение...' : 'Сохранить результат'}
                            </button>
                            <button
                              type="button"
                              disabled={isUpdating}
                              onClick={() => setEditingId(null)}
                              className="px-2.5 py-1 text-xs text-slate-600 border border-slate-200 rounded-md disabled:opacity-50"
                            >
                              Отмена
                            </button>
                          </div>
                        </div>
                      ) : (
                        <div>
                          <div className="text-xs text-slate-700 leading-relaxed">
                            {lab.resultSummary}
                          </div>
                          {lab.isAbnormal && (
                            <div className="mt-1 inline-flex items-center gap-1 text-xs font-medium text-red-700">
                              <AlertTriangle size={12} />
                              Отклонение от нормы
                            </div>
                          )}
                        </div>
                      )}
                    </td>
                    <td className="py-3.5 px-4 whitespace-nowrap">
                      {lab.status === 'Готово' && (
                        <span className="inline-flex items-center gap-1.5 text-xs font-medium text-emerald-700">
                          <CheckCircle2 size={13} />
                          Готово
                        </span>
                      )}
                      {lab.status === 'В работе' && (
                        <span className="inline-flex items-center gap-1.5 text-xs font-medium text-teal-700">
                          <FlaskConical size={13} />
                          В работе
                        </span>
                      )}
                      {lab.status === 'Назначен' && (
                        <span className="inline-flex items-center gap-1.5 text-xs font-medium text-amber-700">
                          <Clock size={13} />
                          Назначен
                        </span>
                      )}
                    </td>
                    <td className="py-3.5 px-4 text-right whitespace-nowrap">
                      {lab.status === 'Назначен' && (
                        <button
                          type="button"
                          disabled={isUpdating}
                          onClick={() =>
                            onUpdateLabTest(lab.id, {status: 'В работе'})
                          }
                          className="px-2.5 py-1 text-xs font-medium text-teal-700 border border-teal-200 bg-teal-50 rounded-md hover:bg-teal-100 disabled:opacity-50 mr-2"
                        >
                          Взять в работу
                        </button>
                      )}
                      {lab.status !== 'Готово' && !isEditing && (
                        <button
                          type="button"
                          disabled={isUpdating}
                          onClick={() => {
                            setEditingId(lab.id);
                            setDraftResult(lab.resultSummary);
                            setDraftAbnormal(lab.isAbnormal);
                          }}
                          className="px-2.5 py-1 text-xs font-medium text-slate-700 border border-slate-200 rounded-md hover:bg-slate-100 disabled:opacity-50"
                        >
                          Внести результат
                        </button>
                      )}
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}
