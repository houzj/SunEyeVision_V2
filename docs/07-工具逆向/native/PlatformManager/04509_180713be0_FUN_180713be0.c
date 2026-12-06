
ulonglong FUN_180713be0(longlong param_1,ulonglong *param_2)

{
  byte bVar1;
  byte *pbVar2;
  char *pcVar3;
  uint uVar4;
  ulonglong uVar5;
  undefined8 uVar6;
  ulonglong uVar7;
  int iVar8;
  ulonglong uStack_28;
  char cStack_20;
  ulonglong uStack_18;
  char cStack_10;
  
code_r0x000180713c01:
  pbVar2 = (byte *)*param_2;
  uVar7 = 0;
  if ((byte *)param_2[1] <= pbVar2) {
code_r0x000180713c1f:
    uVar4 = FUN_1806f7cc0(param_2,uVar7);
    uVar7 = (ulonglong)uVar4;
    *(uint *)(param_2 + 4) = uVar4;
    uVar4 = uVar4 - 1;
    uVar5 = (ulonglong)CONCAT31((int3)(uVar4 >> 8),uVar4 < 0x7f);
    if (uVar4 < 0x7f) goto code_r0x000180713c3e;
    goto code_r0x000180713e9a;
  }
  bVar1 = *pbVar2;
  uVar7 = (ulonglong)bVar1;
  if ((char)bVar1 < '\x01') goto code_r0x000180713c1f;
  *(uint *)(param_2 + 4) = (uint)bVar1;
  *param_2 = (ulonglong)(pbVar2 + 1);
code_r0x000180713c3e:
  iVar8 = (int)uVar7;
  uVar4 = (int)(uVar7 >> 3) - 1;
  uVar5 = (ulonglong)uVar4;
  if (5 < uVar4) goto code_r0x000180713e9a;
  uVar5 = (ulonglong)(int)uVar4;
  switch(uVar4) {
  case 0:
    if (iVar8 != 10) break;
    *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
    if (*(longlong *)(param_1 + 0x18) == lRam000000018085ce30) {
      FUN_180571410(param_1 + 0x18);
    }
    uVar7 = FUN_1806ef7b0(param_2,*(undefined8 *)(param_1 + 0x18));
    if ((char)uVar7 == '\0') goto code_r0x000180713ed3;
    pcVar3 = (char *)*param_2;
    if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == '\x12')) {
      *param_2 = (ulonglong)(pcVar3 + 1);
code_r0x000180713cba:
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
      if (*(longlong *)(param_1 + 0x20) == lRam000000018085ce30) {
        FUN_180571410(param_1 + 0x20);
      }
      uVar7 = FUN_1806ef7b0(param_2,*(undefined8 *)(param_1 + 0x20));
      if ((char)uVar7 == '\0') goto code_r0x000180713ed3;
      pcVar3 = (char *)*param_2;
      if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == '\x1a')) {
        *param_2 = (ulonglong)(pcVar3 + 1);
code_r0x000180713d0f:
        *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 4;
        if (*(longlong *)(param_1 + 0x28) == lRam000000018085ce30) {
          FUN_180571410(param_1 + 0x28);
        }
        uVar7 = FUN_1806ef7b0(param_2,*(undefined8 *)(param_1 + 0x28));
        if ((char)uVar7 == '\0') goto code_r0x000180713ed3;
        pcVar3 = (char *)*param_2;
        if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == '\"')) {
          *param_2 = (ulonglong)(pcVar3 + 1);
code_r0x000180713d64:
          uVar6 = FUN_1806e3e50(param_1);
          uVar7 = FUN_180706530(param_2,uVar6);
          if ((char)uVar7 == '\0') goto code_r0x000180713ed3;
          pcVar3 = (char *)*param_2;
          if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == '(')) {
            *param_2 = (ulonglong)(pcVar3 + 1);
code_r0x000180713da6:
            pbVar2 = (byte *)*param_2;
            if ((pbVar2 < (byte *)param_2[1]) && (bVar1 = *pbVar2, bVar1 < 0x80)) {
              *param_2 = (ulonglong)(pbVar2 + 1);
              uVar5 = (ulonglong)bVar1;
            }
            else {
              uVar7 = FUN_1806f7fc0(param_2,&uStack_28);
              uVar5 = uStack_28;
              if (cStack_20 == '\0') goto code_r0x000180713ed3;
            }
            *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x10;
            *(bool *)(param_1 + 0x38) = uVar5 != 0;
            pcVar3 = (char *)*param_2;
            if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == '0')) {
              *param_2 = (ulonglong)(pcVar3 + 1);
code_r0x000180713e13:
              pbVar2 = (byte *)*param_2;
              if ((pbVar2 < (byte *)param_2[1]) && (bVar1 = *pbVar2, bVar1 < 0x80)) {
                *param_2 = (ulonglong)(pbVar2 + 1);
                uVar5 = (ulonglong)bVar1;
              }
              else {
                uVar7 = FUN_1806f7fc0(param_2,&uStack_18);
                uVar5 = uStack_18;
                if (cStack_10 == '\0') goto code_r0x000180713ed3;
              }
              *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x20;
              *(bool *)(param_1 + 0x39) = uVar5 != 0;
              uVar5 = param_2[1];
              if ((*param_2 == uVar5) &&
                 ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
                  (uVar5 = (ulonglong)(uint)param_2[5], (uint)param_2[3] == (uint)param_2[5])))) {
                *(undefined4 *)(param_2 + 4) = 0;
                *(undefined1 *)((longlong)param_2 + 0x24) = 1;
code_r0x000180713e83:
                return CONCAT71((int7)(uVar5 >> 8),1);
              }
            }
          }
        }
      }
    }
    goto code_r0x000180713c01;
  case 1:
    if (iVar8 == 0x12) goto code_r0x000180713cba;
    break;
  case 2:
    if (iVar8 == 0x1a) goto code_r0x000180713d0f;
    break;
  case 3:
    if (iVar8 == 0x22) goto code_r0x000180713d64;
    break;
  case 4:
    if (iVar8 == 0x28) goto code_r0x000180713da6;
    break;
  case 5:
    if (iVar8 == 0x30) goto code_r0x000180713e13;
  }
code_r0x000180713e9a:
  if (((int)uVar7 == 0) || (uVar5 = uVar7 & 0xffffffffffffff07, (char)uVar5 == '\x04'))
  goto code_r0x000180713e83;
  if ((*(byte *)(param_1 + 8) & 1) == 0) {
    uVar5 = FUN_180571530();
  }
  else {
    uVar5 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
  }
  uVar7 = FUN_1806f41f0(param_2,uVar7,uVar5);
  if ((char)uVar7 == '\0') {
code_r0x000180713ed3:
    return uVar7 & 0xffffffffffffff00;
  }
  goto code_r0x000180713c01;
}

