import { useNavigate } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import { useCreateDream } from '../hooks'
import { DreamForm } from '../components/dream/DreamForm'
import type { DreamFormData } from '../types/dream'

export function CreateDreamPage() {
  const navigate = useNavigate()
  const { t } = useTranslation()
  const { mutate, isPending } = useCreateDream()

  const handleSubmit = (data: DreamFormData) => {
    mutate(data, {
      onSuccess: () => navigate('/'),
    })
  }

  return (
    <div className="max-w-2xl mx-auto">
      <h1 className="text-dream-glow text-2xl font-bold mb-8">{t('createDream.title')}</h1>
      <DreamForm onSubmit={handleSubmit} isSubmitting={isPending} submitLabel={t('createDream.title')} />
    </div>
  )
}
