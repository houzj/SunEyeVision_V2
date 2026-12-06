
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180701fd0(char *param_1,undefined8 param_2)

{
  char cVar1;
  char *pcVar2;
  char *pcVar3;
  char *pcVar4;
  undefined1 auStack_58 [32];
  undefined8 auStack_38 [3];
  ulonglong uStack_20;
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  pcVar4 = param_1;
  if (0xf < *(ulonglong *)(param_1 + 0x18)) {
    pcVar4 = *(char **)param_1;
  }
  pcVar3 = pcVar4 + *(longlong *)(param_1 + 0x10);
  for (; pcVar4 < pcVar3; pcVar4 = pcVar4 + 1) {
    if (*pcVar4 != ' ') goto joined_r0x00018070202a;
  }
  goto code_r0x000180702012;
  while (pcVar3 = pcVar2 + -1, pcVar2[-1] == ' ') {
joined_r0x00018070202a:
    pcVar2 = pcVar3;
    if (pcVar2 <= pcVar4) goto code_r0x000180702012;
  }
  if ((pcVar4 < pcVar2) &&
     (((cVar1 = *pcVar4, *(bool *)param_2 = cVar1 == '-', cVar1 != '-' && (*pcVar4 != '+')) ||
      (pcVar4 = pcVar4 + 1, pcVar4 < pcVar2)))) {
    pcVar3 = param_1;
    if (0xf < *(ulonglong *)(param_1 + 0x18)) {
      pcVar3 = *(char **)param_1;
    }
    pcVar4 = (char *)FUN_1805815f0(param_1,auStack_38,(longlong)pcVar4 - (longlong)pcVar3,
                                   (longlong)pcVar2 - (longlong)pcVar4);
    if (param_1 != pcVar4) {
      if (0xf < *(ulonglong *)(param_1 + 0x18)) {
        func_0x000180745cac(*(undefined8 *)param_1);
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
      FUN_180581c90(param_1,pcVar4);
    }
    if (0xf < uStack_20) {
      func_0x000180745cac(auStack_38[0]);
    }
    FUN_180745b60(uStack_18 ^ (ulonglong)auStack_58);
    return;
  }
code_r0x000180702012:
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_58);
  return;
}

