import { useParams, useNavigate } from 'react-router-dom'
import { useDream, useUpdateDream } from '../hooks'
import { DreamForm } from '../components/dream/DreamForm'
import { Spinner } from '../components/ui'
import type { DreamFormData } from '../types/dream'

export function EditDreamPage() {
  const { id } = useParams<{ id: string }>()
  const navigate = useNavigate()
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
    return <div className="text-red-400 text-center py-20">找不到該夢境</div>
  }

  const handleSubmit = (data: DreamFormData) => {
    mutate(data, {
      onSuccess: () => navigate(`/dreams/${id}`),
    })
  }

  return (
    <div className="max-w-2xl mx-auto">
      <h1 className="text-dream-glow text-2xl font-bold mb-8">編輯夢境</h1>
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
        submitLabel="儲存變更"
      />
    </div>
  )
}
