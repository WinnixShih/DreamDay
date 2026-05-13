import { useParams, useNavigate } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import { useDream, useUpdateDream } from '../hooks'
import { DreamForm } from '../components/dream/DreamForm'
import { Spinner } from '../components/ui'
import type { DreamFormData } from '../types/dream'

export function EditDreamPage() {
  const { id } = useParams<{ id: string }>()
  const navigate = useNavigate()
  const { t } = useTranslation()
  const { data: dream, isLoading, error } = useDream(id!)
  const { mutate, isPending } = useUpdateDream(id!)

  if (isLoading) {
    return (
      <div className="flex justify-center py-20">
        <Spinner className="text-dream-glow h-8 w-8" />
      </div>
    )
  }

  if (error || !dream) {
    return <div className="text-red-400 text-center py-20">{t('dreamDetail.notFound')}</div>
  }

  const handleSubmit = (data: DreamFormData) => {
    mutate(data, {
      onSuccess: () => navigate(`/dreams/${id}`),
    })
  }

  return (
    <div className="max-w-2xl mx-auto">
      <h1 className="text-dream-glow text-2xl font-bold mb-8">{t('editDream.title')}</h1>
      <DreamForm
        defaultValues={{
          title: dream.title,
          content: dream.content,
          dreamDate: dream.dreamDate,
          emotion: dream.emotion,
          dreamType: dream.dreamType,
        }}
        onSubmit={handleSubmit}
        isSubmitting={isPending}
        submitLabel={t('form.save')}
      />
    </div>
  )
}
