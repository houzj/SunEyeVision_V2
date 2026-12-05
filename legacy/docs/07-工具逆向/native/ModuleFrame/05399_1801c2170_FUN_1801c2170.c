
ulonglong FUN_1801c2170(longlong param_1,ulonglong *param_2)

{
  byte bVar1;
  byte *pbVar2;
  char *pcVar3;
  uint uVar4;
  ulonglong uVar5;
  undefined8 uVar6;
  ulonglong uVar7;
  int iVar8;
  ulonglong local_28;
  char local_20;
  ulonglong local_18;
  char local_10;
  
LAB_1801c2191:
  pbVar2 = (byte *)*param_2;
  uVar7 = 0;
  if ((byte *)param_2[1] <= pbVar2) {
LAB_1801c21af:
    uVar4 = FUN_1801a6440(param_2,uVar7);
    uVar7 = (ulonglong)uVar4;
    *(uint *)(param_2 + 4) = uVar4;
    uVar4 = uVar4 - 1;
    uVar5 = (ulonglong)CONCAT31((int3)(uVar4 >> 8),uVar4 < 0x7f);
    if (uVar4 < 0x7f) goto LAB_1801c21ce;
    goto LAB_1801c242a;
  }
  bVar1 = *pbVar2;
  uVar7 = (ulonglong)bVar1;
  if ((char)bVar1 < '\x01') goto LAB_1801c21af;
  *(uint *)(param_2 + 4) = (uint)bVar1;
  *param_2 = (ulonglong)(pbVar2 + 1);
LAB_1801c21ce:
  iVar8 = (int)uVar7;
  uVar4 = (int)(uVar7 >> 3) - 1;
  uVar5 = (ulonglong)uVar4;
  if (5 < uVar4) goto LAB_1801c242a;
  uVar5 = (ulonglong)(int)uVar4;
  switch(uVar4) {
  case 0:
    if (iVar8 != 10) break;
    *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
    if (*(longlong *)(param_1 + 0x18) == DAT_1802b15e8) {
      FUN_180001ac0(param_1 + 0x18);
    }
    uVar7 = FUN_18019dfe0(param_2,*(undefined8 *)(param_1 + 0x18));
    if ((char)uVar7 == '\0') goto LAB_1801c2463;
    pcVar3 = (char *)*param_2;
    if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == '\x12')) {
      *param_2 = (ulonglong)(pcVar3 + 1);
LAB_1801c224a:
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
      if (*(longlong *)(param_1 + 0x20) == DAT_1802b15e8) {
        FUN_180001ac0(param_1 + 0x20);
      }
      uVar7 = FUN_18019dfe0(param_2,*(undefined8 *)(param_1 + 0x20));
      if ((char)uVar7 == '\0') goto LAB_1801c2463;
      pcVar3 = (char *)*param_2;
      if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == '\x1a')) {
        *param_2 = (ulonglong)(pcVar3 + 1);
LAB_1801c229f:
        *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 4;
        if (*(longlong *)(param_1 + 0x28) == DAT_1802b15e8) {
          FUN_180001ac0(param_1 + 0x28);
        }
        uVar7 = FUN_18019dfe0(param_2,*(undefined8 *)(param_1 + 0x28));
        if ((char)uVar7 == '\0') goto LAB_1801c2463;
        pcVar3 = (char *)*param_2;
        if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == '\"')) {
          *param_2 = (ulonglong)(pcVar3 + 1);
LAB_1801c22f4:
          uVar6 = FUN_180192420(param_1);
          uVar7 = FUN_1801b4d20(param_2,uVar6);
          if ((char)uVar7 == '\0') goto LAB_1801c2463;
          pcVar3 = (char *)*param_2;
          if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == '(')) {
            *param_2 = (ulonglong)(pcVar3 + 1);
LAB_1801c2336:
            pbVar2 = (byte *)*param_2;
            if ((pbVar2 < (byte *)param_2[1]) && (bVar1 = *pbVar2, bVar1 < 0x80)) {
              *param_2 = (ulonglong)(pbVar2 + 1);
              uVar5 = (ulonglong)bVar1;
            }
            else {
              uVar7 = FUN_1801a6740(param_2,&local_28);
              uVar5 = local_28;
              if (local_20 == '\0') goto LAB_1801c2463;
            }
            *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x10;
            *(bool *)(param_1 + 0x38) = uVar5 != 0;
            pcVar3 = (char *)*param_2;
            if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == '0')) {
              *param_2 = (ulonglong)(pcVar3 + 1);
LAB_1801c23a3:
              pbVar2 = (byte *)*param_2;
              if ((pbVar2 < (byte *)param_2[1]) && (bVar1 = *pbVar2, bVar1 < 0x80)) {
                *param_2 = (ulonglong)(pbVar2 + 1);
                uVar5 = (ulonglong)bVar1;
              }
              else {
                uVar7 = FUN_1801a6740(param_2,&local_18);
                uVar5 = local_18;
                if (local_10 == '\0') goto LAB_1801c2463;
              }
              *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x20;
              *(bool *)(param_1 + 0x39) = uVar5 != 0;
              uVar5 = param_2[1];
              if ((*param_2 == uVar5) &&
                 ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
                  (uVar5 = (ulonglong)(uint)param_2[5], (uint)param_2[3] == (uint)param_2[5])))) {
                *(undefined4 *)(param_2 + 4) = 0;
                *(undefined1 *)((longlong)param_2 + 0x24) = 1;
LAB_1801c2413:
                return CONCAT71((int7)(uVar5 >> 8),1);
              }
            }
          }
        }
      }
    }
    goto LAB_1801c2191;
  case 1:
    if (iVar8 == 0x12) goto LAB_1801c224a;
    break;
  case 2:
    if (iVar8 == 0x1a) goto LAB_1801c229f;
    break;
  case 3:
    if (iVar8 == 0x22) goto LAB_1801c22f4;
    break;
  case 4:
    if (iVar8 == 0x28) goto LAB_1801c2336;
    break;
  case 5:
    if (iVar8 == 0x30) goto LAB_1801c23a3;
  }
LAB_1801c242a:
  if (((int)uVar7 == 0) || (uVar5 = uVar7 & 0xffffffffffffff07, (char)uVar5 == '\x04'))
  goto LAB_1801c2413;
  if ((*(byte *)(param_1 + 8) & 1) == 0) {
    uVar5 = FUN_180001be0();
  }
  else {
    uVar5 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
  }
  uVar7 = FUN_1801a2980(param_2,uVar7,uVar5);
  if ((char)uVar7 == '\0') {
LAB_1801c2463:
    return uVar7 & 0xffffffffffffff00;
  }
  goto LAB_1801c2191;
}

