import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { useTranslation } from 'react-i18next'
import { dreamSchema, EMOTIONS, DREAM_TYPES, EMOTION_LABELS, DREAM_TYPE_LABELS } from '../../types/dream'
import type { DreamFormData } from '../../types/dream'
import { Button, Input, Textarea, Select } from '../ui'

interface DreamFormProps {
  defaultValues?: Partial<DreamFormData>
  onSubmit: (data: DreamFormData) => void
  isSubmitting?: boolean
  submitLabel?: string
}

export function DreamForm({
  defaultValues,
  onSubmit,
  isSubmitting = false,
  submitLabel,
}: DreamFormProps) {
  const { t } = useTranslation()
  const resolvedSubmitLabel = submitLabel ?? t('form.save')
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<DreamFormData>({
    resolver: zodResolver(dreamSchema),
    defaultValues: {
      emotion: 'Neutral',
      dreamType: 'Normal',
      dreamDate: new Date().toISOString().slice(0, 10),
      ...defaultValues,
    },
  })

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-5">
      <Input
        label={t('form.title')}
        {...register('title')}
        error={errors.title?.message}
        placeholder={t('form.titlePlaceholder')}
      />
      <Textarea
        label={t('form.content')}
        rows={6}
        {...register('content')}
        error={errors.content?.message}
        placeholder={t('form.contentPlaceholder')}
      />
      <Input
        label={t('form.dreamDate')}
        type="date"
        {...register('dreamDate')}
        error={errors.dreamDate?.message}
      />
      <Select label={t('form.emotion')} {...register('emotion')} error={errors.emotion?.message}>
        {EMOTIONS.map((e) => (
          <option key={e} value={e}>
            {EMOTION_LABELS[e]}
          </option>
        ))}
      </Select>
      <Select label={t('form.dreamType')} {...register('dreamType')} error={errors.dreamType?.message}>
        {DREAM_TYPES.map((type) => (
          <option key={type} value={type}>
            {DREAM_TYPE_LABELS[type]}
          </option>
        ))}
      </Select>
      <Button type="submit" isLoading={isSubmitting} className="w-full">
        {resolvedSubmitLabel}
      </Button>
    </form>
  )
}
