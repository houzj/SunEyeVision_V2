
void FUN_180187670(char *param_1)

{
  longlong lVar1;
  char *pcVar2;
  
  pcVar2 = param_1;
  if (0xf < *(ulonglong *)(param_1 + 0x18)) {
    pcVar2 = *(char **)param_1;
  }
  lVar1 = *(longlong *)(param_1 + 0x10);
  if (0xf < *(ulonglong *)(param_1 + 0x18)) {
    param_1 = *(char **)param_1;
  }
  for (; param_1 != pcVar2 + lVar1; param_1 = param_1 + 1) {
    if ((byte)(*param_1 + 0xbfU) < 0x1a) {
      *param_1 = *param_1 + ' ';
    }
  }
  return;
}

