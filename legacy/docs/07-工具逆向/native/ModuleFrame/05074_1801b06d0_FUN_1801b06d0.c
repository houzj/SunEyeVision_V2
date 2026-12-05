
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801b06d0(char *param_1,undefined8 param_2)

{
  char cVar1;
  char *pcVar2;
  char *pcVar3;
  char *pcVar4;
  undefined1 auStack_58 [32];
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  pcVar4 = param_1;
  if (0xf < *(ulonglong *)(param_1 + 0x18)) {
    pcVar4 = *(char **)param_1;
  }
  pcVar3 = pcVar4 + *(longlong *)(param_1 + 0x10);
  while( true ) {
    if (pcVar3 <= pcVar4) {
      return 0;
    }
    if (*pcVar4 != ' ') break;
    pcVar4 = pcVar4 + 1;
  }
  do {
    pcVar2 = pcVar3;
    if (pcVar2 <= pcVar4) {
      return 0;
    }
    pcVar3 = pcVar2 + -1;
  } while (pcVar2[-1] == ' ');
  if ((pcVar4 < pcVar2) &&
     (((cVar1 = *pcVar4, *(bool *)param_2 = cVar1 == '-', cVar1 != '-' && (*pcVar4 != '+')) ||
      (pcVar4 = pcVar4 + 1, pcVar4 < pcVar2)))) {
    pcVar3 = param_1;
    if (0xf < *(ulonglong *)(param_1 + 0x18)) {
      pcVar3 = *(char **)param_1;
    }
    pcVar4 = (char *)FUN_18008d0b0(param_1,local_38,(longlong)pcVar4 - (longlong)pcVar3,
                                   (longlong)pcVar2 - (longlong)pcVar4);
    if (param_1 != pcVar4) {
      if (0xf < *(ulonglong *)(param_1 + 0x18)) {
        operator_delete(*(void **)param_1);
      }
      param_1[0x18] = '\x0f';
      param_1[0x19] = '\0';
      param_1[0x1a] = '\0';
      param_1[0x1b] = '\0';
      param_1[0x1c] = '\0';
      param_1[0x1d] = '\0';
      param_1[0x1e] = '\0';
      param_1[0x1f] = '\0';
      param_1[0x10] = '\0';
      param_1[0x11] = '\0';
      param_1[0x12] = '\0';
      param_1[0x13] = '\0';
      param_1[0x14] = '\0';
      param_1[0x15] = '\0';
      param_1[0x16] = '\0';
      param_1[0x17] = '\0';
      *param_1 = '\0';
      FUN_18001f540(param_1,pcVar4);
    }
    if (0xf < local_20) {
      operator_delete(local_38[0]);
    }
    return 1;
  }
  return 0;
}

