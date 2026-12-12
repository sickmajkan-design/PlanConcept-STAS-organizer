import { CheckCircleOutlined, FileDownloadOutlined, SchoolOutlined, UploadFileOutlined } from '@mui/icons-material';
import {
  Alert,
  Box,
  Button,
  Chip,
  Paper,
  Stack,
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableRow,
  Typography,
} from '@mui/material';
import { useCallback, useRef, useState } from 'react';
import { Link as RouterLink, useSearchParams } from 'react-router-dom';

import { toApiError } from '../../api/apiError';
import type { AccommodationImportPreview, AccommodationImportResult } from '../../api/types';
import { GuidedTour } from '../../components/GuidedTour';
import { PageHeader } from '../../components/PageHeader';
import {
  useImportAccommodations,
  usePreviewAccommodationImport,
} from '../../features/accommodations/useAccommodations';
import { useEnumLabel } from '../../i18n/enumLabels';
import { useI18n, useT } from '../../i18n/useI18n';
import { paths } from '../../routes/paths';
import { formatDate, formatMoney } from '../../utils/formatting';
import { DropArea } from '../../components/files/DropArea';
import { EXAMPLE_PREVIEW, IMPORT_TOUR, IMPORT_TOUR_PREVIEW_FROM } from './importTour';

const MAX_BYTES = 10 * 1024 * 1024;

/**
 * Bring in a whole housing list, one row per flat and day of moving in, checked before anything
 * is saved. Columns are found by name, so a list kept in Excel works as long
 * as the headings say what each column holds.
 */
export function AccommodationImportPage() {
  const t = useT();
  const { locale } = useI18n();
  const enumLabel = useEnumLabel();
  const input = useRef<HTMLInputElement>(null);

  const [file, setFile] = useState<File | null>(null);
  const [problem, setProblem] = useState<string | null>(null);
  const [filePreview, setPreview] = useState<AccommodationImportPreview | null>(null);
  // The guide opens from its button, or straight away when somebody comes from the help page.
  const [params] = useSearchParams();
  const [tourOpen, setTourOpen] = useState(params.get('vodic') === '1');
  const [tourStep, setTourStep] = useState(0);
  const onTourStep = useCallback((index: number) => setTourStep(index), []);
  const example = tourOpen && tourStep >= IMPORT_TOUR_PREVIEW_FROM;
  const preview = example ? EXAMPLE_PREVIEW : filePreview;
  const [result, setResult] = useState<AccommodationImportResult | null>(null);

  const previewMutation = usePreviewAccommodationImport();
  const importMutation = useImportAccommodations();

  const reset = () => {
    setFile(null);
    setPreview(null);
    setResult(null);
    setProblem(null);
  };

  const choose = async (chosen: File | undefined) => {
    setProblem(null);
    setPreview(null);
    setResult(null);

    if (!chosen) return;

    const extension = chosen.name.slice(chosen.name.lastIndexOf('.')).toLowerCase();

    if (extension !== '.csv' && extension !== '.xlsx') {
      setProblem(t('accommodationImport.badType'));
      return;
    }

    if (chosen.size > MAX_BYTES) {
      setProblem(t('accommodationImport.tooBig'));
      return;
    }

    setFile(chosen);

    try {
      setPreview(await previewMutation.mutateAsync(chosen));
    } catch (err) {
      setProblem(toApiError(err).message);
    }
  };

  const commit = async () => {
    if (!file) return;

    try {
      setResult(await importMutation.mutateAsync(file));
    } catch (err) {
      setProblem(toApiError(err).message);
    }
  };

  const importable = preview ? preview.totalRows - preview.problemCount : 0;

  return (
    <Box sx={{ maxWidth: 1100 }}>
      <PageHeader
        title={t('accommodationImport.title')}
        description={t('accommodationImport.description')}
        action={{
          label: t('importTour.button'),
          icon: <SchoolOutlined />,
          onClick: () => {
            setTourStep(0);
            setTourOpen(true);
          },
        }}
      />

      <GuidedTour
        open={tourOpen}
        onClose={() => setTourOpen(false)}
        onStep={onTourStep}
        label={t('importTour.button')}
        steps={IMPORT_TOUR.map((step) => ({
          target: 'target' in step ? step.target : undefined,
          title: t(`importTour.${step.key}.title`),
          body: t(`importTour.${step.key}.body`),
        }))}
      />

      {problem && (
        <Alert severity="error" sx={{ mb: 2 }}>
          {problem}
        </Alert>
      )}

      {result && !tourOpen ? (
        <Paper variant="outlined" sx={{ p: 3 }}>
          <Stack spacing={2} sx={{ alignItems: 'flex-start' }}>
            <Stack direction="row" spacing={1} sx={{ alignItems: 'center' }}>
              <CheckCircleOutlined color="success" />
              <Typography variant="h6">{t('accommodationImport.done')}</Typography>
            </Stack>
            <Typography>
              {t('accommodationImport.doneSummary', {
                accommodations: result.createdAccommodations,
                stays: result.createdStays,
                customers: result.createdCustomers,
                projects: result.createdProjects,
                skipped: result.skippedCount,
              })}
            </Typography>
            <Stack direction="row" spacing={1} useFlexGap sx={{ flexWrap: 'wrap' }}>
              <Button variant="contained" component={RouterLink} to={paths.accommodations}>
                {t('accommodationImport.toList')}
              </Button>
              <Button onClick={reset}>{t('accommodationImport.another')}</Button>
            </Stack>
          </Stack>
        </Paper>
      ) : (
        <Stack spacing={2}>
          <DropArea onFile={(f) => void choose(f)}>
<Paper variant="outlined" sx={{ p: 3 }}>
            <Stack spacing={2} sx={{ alignItems: 'flex-start' }}>
              <Typography variant="body2" color="text.secondary" sx={{ maxWidth: 680 }}>
                {t('accommodationImport.columnsHint')}
              </Typography>
              <Stack direction="row" spacing={1} useFlexGap sx={{ flexWrap: 'wrap' }}>
                <input
                  ref={input}
                  type="file"
                  hidden
                  accept=".csv,.xlsx"
                  onChange={(event) => {
                    void choose(event.target.files?.[0]);
                    event.target.value = '';
                  }}
                />
                <Button
                  data-tour="choose"
                  variant="contained"
                  startIcon={<UploadFileOutlined />}
                  loading={previewMutation.isPending}
                  onClick={() => input.current?.click()}
                >
                  {file ? t('accommodationImport.chooseOther') : t('accommodationImport.choose')}
                </Button>
                <Button
                  data-tour="template"
                  variant="outlined"
                  startIcon={<FileDownloadOutlined />}
                  href={`${import.meta.env.BASE_URL}smjestaj-sablon.xlsx`}
                  download
                >
                  {t('accommodationImport.template')}
                </Button>
              </Stack>
              {file && (
                <Typography variant="body2" color="text.secondary">
                  {file.name}
                </Typography>
              )}
            </Stack>
          </Paper>
</DropArea>

          {preview && (
            <Paper variant="outlined" data-tour="preview">
              {example && (
                <Alert severity="info" sx={{ m: 2, mb: 0 }}>
                  {t('importTour.example')}
                </Alert>
              )}
              <Stack
                data-tour="summary"
                direction="row"
                spacing={1}
                useFlexGap
                sx={{ p: 2, flexWrap: 'wrap', alignItems: 'center' }}
              >
                {preview.newAccommodationCount > 0 && (
                  <Chip
                    color="info"
                    label={t('accommodationImport.newAccommodations', { count: preview.newAccommodationCount })}
                  />
                )}
                {preview.newStayCount > 0 && (
                  <Chip
                    color="success"
                    label={t('accommodationImport.newStays', { count: preview.newStayCount })}
                  />
                )}
                {preview.newCustomerCount > 0 && (
                  <Chip label={t('accommodationImport.newCustomers', { count: preview.newCustomerCount })} />
                )}
                {preview.newProjectCount > 0 && (
                  <Chip label={t('accommodationImport.newProjects', { count: preview.newProjectCount })} />
                )}
                {preview.problemCount > 0 && (
                  <Chip
                    color="error"
                    label={t('accommodationImport.problemCount', { count: preview.problemCount })}
                  />
                )}
                <Box sx={{ flex: 1 }} />
                <Button
                  data-tour="commit"
                  variant="contained"
                  disabled={example || preview.newAccommodationCount + preview.newStayCount === 0 || importable === 0}
                  loading={importMutation.isPending}
                  onClick={() => void commit()}
                >
                  {t('accommodationImport.import')}
                </Button>
              </Stack>

              <Box sx={{ overflowX: 'auto' }}>
                <Table size="small">
                  <TableHead>
                    <TableRow>
                      <TableCell>#</TableCell>
                      <TableCell>{t('accommodations.address')}</TableCell>
                      <TableCell align="right">{t('accommodationImport.rent')}</TableCell>
                      <TableCell>{t('employees.title')}</TableCell>
                      <TableCell>{t('accommodations.startDate')}</TableCell>
                      <TableCell>{t('accommodationImport.creates')}</TableCell>
                      <TableCell>{t('accommodationImport.result')}</TableCell>
                    </TableRow>
                  </TableHead>
                  <TableBody>
                    {preview.rows.map((row, index) => (
                      <TableRow key={index} hover>
                        <TableCell>{row.rowNumber}</TableCell>
                        <TableCell>{row.name || row.address || '—'}</TableCell>
                        <TableCell align="right">{formatMoney(row.monthlyRent, locale)}</TableCell>
                        <TableCell>{row.employeeName || row.employeeText || '—'}</TableCell>
                        <TableCell sx={{ whiteSpace: 'nowrap' }}>
                          {row.moveIn ? formatDate(row.moveIn) : '—'}
                        </TableCell>
                        <TableCell>
                          {[
                            row.createsAccommodation ? t('accommodationImport.createsAccommodation') : null,
                            row.createsStay ? t('accommodationImport.createsStay') : null,
                            row.createsCustomer
                              ? t('accommodationImport.createsCustomer', { name: row.companyName ?? '' })
                              : null,
                            row.createsProject
                              ? t('accommodationImport.createsProject', { name: row.projectText ?? '' })
                              : null,
                          ]
                            .filter(Boolean)
                            .join(' + ') || '—'}
                        </TableCell>
                        <TableCell>
                          <Chip
                            size="small"
                            variant="outlined"
                            color={row.status === 'Ready' ? 'success' : 'error'}
                            label={enumLabel('accommodationImportRowStatus', row.status)}
                          />
                        </TableCell>
                      </TableRow>
                    ))}
                  </TableBody>
                </Table>
              </Box>
              {preview.totalRows > preview.rows.length && (
                <Typography variant="body2" color="text.secondary" sx={{ p: 2 }}>
                  {t('accommodationImport.partial', { shown: preview.rows.length, total: preview.totalRows })}
                </Typography>
              )}
            </Paper>
          )}
        </Stack>
      )}
    </Box>
  );
}
