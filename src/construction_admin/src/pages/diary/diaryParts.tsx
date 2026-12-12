import { CloseOutlined } from '@mui/icons-material';
import { Box, IconButton, Typography } from '@mui/material';
import { useQuery } from '@tanstack/react-query';
import { useEffect, useState } from 'react';

import { siteDiaryApi, type DiaryPhoto } from '../../api/siteDiary';
import { useT } from '../../i18n/useI18n';
import { formatTimeOfDay, splitMinutes } from '../../utils/formatting';

/** `48:30`, the way hours are written in the diary. */
export function hoursText(minutes: number): string {
  const { hours, minutes: rest } = splitMinutes(minutes);
  return `${hours}:${String(rest).padStart(2, '0')}`;
}

/** One picture of a day. It sits behind sign-in, so it is fetched and shown from a local address. */
export function DiaryPicture({
  projectId,
  date,
  photo,
  height,
  onDelete,
}: {
  projectId: string;
  date: string;
  photo: DiaryPhoto;
  height: number;
  onDelete?: () => void;
}) {
  const t = useT();
  const { data: blob } = useQuery({
    queryKey: ['siteDiary', 'photo', photo.id],
    queryFn: () => siteDiaryApi.photoBlob(projectId, date, photo.id),
    staleTime: Infinity,
  });
  const [url, setUrl] = useState<string>();

  useEffect(() => {
    if (!blob) return;
    const next = URL.createObjectURL(blob);
    setUrl(next);
    return () => URL.revokeObjectURL(next);
  }, [blob]);

  const label = [photo.caption, photo.takenAt ? formatTimeOfDay(photo.takenAt) : null].filter(Boolean).join(' · ');

  return (
    <Box sx={{ position: 'relative', breakInside: 'avoid' }}>
      <Box
        component="a"
        href={url}
        target="_blank"
        rel="noreferrer"
        sx={{ display: 'block', height, borderRadius: 2, overflow: 'hidden', bgcolor: 'action.hover' }}
      >
        {url && (
          <Box component="img" src={url} alt={label || photo.fileName} sx={{ width: '100%', height: '100%', objectFit: 'cover' }} />
        )}
      </Box>
      {label && (
        <Typography variant="caption" color="text.secondary">
          {label}
        </Typography>
      )}
      {onDelete && (
        <IconButton
          size="small"
          aria-label={t('diary.deletePhoto')}
          onClick={onDelete}
          sx={{ position: 'absolute', top: 4, right: 4, bgcolor: 'background.paper', '&:hover': { bgcolor: 'background.paper' } }}
        >
          <CloseOutlined fontSize="small" />
        </IconButton>
      )}
    </Box>
  );
}
