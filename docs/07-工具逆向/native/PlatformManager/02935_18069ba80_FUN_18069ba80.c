
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18069ba80(undefined8 param_1,char *param_2)

{
  char *pcVar1;
  char cVar2;
  longlong lVar3;
  undefined4 uVar4;
  longlong lVar5;
  undefined1 auStack_58 [32];
  char acStack_38 [32];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  if (param_2 == (char *)0x0) {
    FUN_180745b60(uStack_18 ^ (ulonglong)auStack_58);
    return;
  }
  uVar4 = atoi(param_2);
  acStack_38[0] = '\0';
  acStack_38[1] = '\0';
  acStack_38[2] = '\0';
  acStack_38[3] = '\0';
  acStack_38[4] = '\0';
  acStack_38[5] = '\0';
  acStack_38[6] = '\0';
  acStack_38[7] = '\0';
  acStack_38[8] = '\0';
  acStack_38[9] = '\0';
  acStack_38[10] = '\0';
  acStack_38[0xb] = '\0';
  acStack_38[0xc] = '\0';
  acStack_38[0xd] = '\0';
  acStack_38[0xe] = '\0';
  acStack_38[0xf] = '\0';
  acStack_38[0x10] = '\0';
  acStack_38[0x11] = '\0';
  acStack_38[0x12] = '\0';
  acStack_38[0x13] = '\0';
  acStack_38[0x14] = '\0';
  acStack_38[0x15] = '\0';
  acStack_38[0x16] = '\0';
  acStack_38[0x17] = '\0';
  acStack_38[0x18] = '\0';
  acStack_38[0x19] = '\0';
  acStack_38[0x1a] = '\0';
  acStack_38[0x1b] = '\0';
  acStack_38[0x1c] = '\0';
  acStack_38[0x1d] = '\0';
  acStack_38[0x1e] = '\0';
  acStack_38[0x1f] = 0;
  _snprintf(acStack_38,0x1f,&UNK_1807c90b0,uVar4);
  cVar2 = *param_2;
  while (cVar2 != '\0') {
    pcVar1 = param_2 + 1;
    param_2 = param_2 + 1;
    cVar2 = *pcVar1;
  }
  lVar5 = -1;
  do {
    lVar3 = lVar5 + 1;
    lVar5 = lVar5 + 1;
  } while (acStack_38[lVar3] != '\0');
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_58);
  return;
}

