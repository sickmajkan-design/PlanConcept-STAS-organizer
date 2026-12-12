import { Button, Dialog, DialogActions, DialogContent, DialogContentText, DialogTitle } from '@mui/material';
import type { MessageKey } from '../i18n/en';
import { useT } from '../i18n/useI18n';

/** For someone whose screen has the button but who may not do this part of it: says which part, and nothing about it. */
export function NoRightDialog({ what, open, onClose }: { what: MessageKey; open: boolean; onClose: () => void }) {
  const t = useT();

  return (
    <Dialog open={open} onClose={onClose} maxWidth="xs" fullWidth>
      <DialogTitle>{t('noRight.title')}</DialogTitle>
      <DialogContent>
        <DialogContentText>{t(what)}</DialogContentText>
        <DialogContentText sx={{ mt: 1 }}>{t('noRight.finance')}</DialogContentText>
      </DialogContent>
      <DialogActions>
        <Button onClick={onClose}>{t('common.close')}</Button>
      </DialogActions>
    </Dialog>
  );
}
