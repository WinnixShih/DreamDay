import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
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
  submitLabel = '儲存',
}: DreamFormProps) {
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
        label="標題"
        {...register('title')}
        error={errors.title?.message}
        placeholder="今晚的夢境..."
      />
      <Textarea
        label="內容"
        rows={6}
        {...register('content')}
        error={errors.content?.message}
        placeholder="描述你的夢境..."
      />
      <Input
        label="夢境日期"
        type="date"
        {...register('dreamDate')}
        error={errors.dreamDate?.message}
      />
      <Select label="情緒" {...register('emotion')} error={errors.emotion?.message}>
        {EMOTIONS.map((e) => (
          <option key={e} value={e}>
            {EMOTION_LABELS[e]}
          </option>
        ))}
      </Select>
      <Select label="夢境類型" {...register('dreamType')} error={errors.dreamType?.message}>
        {DREAM_TYPES.map((t) => (
          <option key={t} value={t}>
            {DREAM_TYPE_LABELS[t]}
          </option>
        ))}
      </Select>
      <Button type="submit" isLoading={isSubmitting} className="w-full">
        {submitLabel}
      </Button>
    </form>
  )
}
