
ulonglong FUN_1801c3450(longlong param_1,ulonglong *param_2)

{
  ulonglong *puVar1;
  byte bVar2;
  byte *pbVar3;
  char *pcVar4;
  uint uVar5;
  ulonglong uVar6;
  undefined8 uVar7;
  ulonglong uVar8;
  int iVar9;
  undefined8 local_res10;
  ulonglong local_48;
  char local_40;
  ulonglong local_38;
  char local_30;
  
LAB_1801c3470:
  pbVar3 = (byte *)*param_2;
  uVar8 = 0;
  if ((byte *)param_2[1] <= pbVar3) {
LAB_1801c348d:
    uVar5 = FUN_1801a6440(param_2,uVar8);
    uVar8 = (ulonglong)uVar5;
    *(uint *)(param_2 + 4) = uVar5;
    uVar5 = uVar5 - 1;
    uVar6 = (ulonglong)CONCAT31((int3)(uVar5 >> 8),uVar5 < 0x7f);
    if (uVar5 < 0x7f) goto LAB_1801c34ac;
    goto LAB_1801c37b2;
  }
  bVar2 = *pbVar3;
  uVar8 = (ulonglong)bVar2;
  if ((char)bVar2 < '\x01') goto LAB_1801c348d;
  *(uint *)(param_2 + 4) = (uint)bVar2;
  *param_2 = (ulonglong)(pbVar3 + 1);
LAB_1801c34ac:
  iVar9 = (int)uVar8;
  uVar5 = (int)(uVar8 >> 3) - 2;
  uVar6 = (ulonglong)uVar5;
  if (6 < uVar5) goto LAB_1801c37b2;
  uVar6 = (ulonglong)(int)uVar5;
  switch(uVar5) {
  case 0:
    if (iVar9 != 0x12) break;
    puVar1 = param_2 + 7;
    *(int *)puVar1 = (int)*puVar1 + -1;
    if ((int)*puVar1 < 0) goto LAB_1801c37eb;
    while( true ) {
      uVar7 = FUN_1801b3850(param_1 + 0x18,0);
      FUN_1801a61f0(param_2);
      uVar6 = FUN_1801c3820(uVar7,param_2);
      if (((char)uVar6 == '\0') || (uVar6 = FUN_1801a5d10(param_2), (char)uVar6 == '\0'))
      goto LAB_1801c37eb;
      pcVar4 = (char *)*param_2;
      if (((char *)param_2[1] <= pcVar4) || (*pcVar4 != '\x12')) break;
      *param_2 = (ulonglong)(pcVar4 + 1);
    }
    *(int *)(param_2 + 7) = (int)param_2[7] + 1;
    if ((pcVar4 < (char *)param_2[1]) && (*pcVar4 == '\x1a')) {
      *param_2 = (ulonglong)(pcVar4 + 1);
LAB_1801c355a:
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
      if (*(longlong *)(param_1 + 0x30) == DAT_1802b15e8) {
        FUN_180001ac0(param_1 + 0x30);
      }
      uVar6 = FUN_18019dfe0(param_2);
      if ((char)uVar6 == '\0') goto LAB_1801c37eb;
      pcVar4 = (char *)*param_2;
      if ((pcVar4 < (char *)param_2[1]) && (*pcVar4 == ' ')) {
        *param_2 = (ulonglong)(pcVar4 + 1);
LAB_1801c35af:
        if (((byte *)*param_2 < (byte *)param_2[1]) && (bVar2 = *(byte *)*param_2, bVar2 < 0x80)) {
          *(ulonglong *)(param_1 + 0x38) = (ulonglong)bVar2;
          *param_2 = *param_2 + 1;
        }
        else {
          FUN_1801a6740(param_2);
          *(ulonglong *)(param_1 + 0x38) = local_48;
          uVar6 = local_48;
          if (local_40 == '\0') goto LAB_1801c37eb;
        }
        *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 4;
        pcVar4 = (char *)*param_2;
        if ((pcVar4 < (char *)param_2[1]) && (*pcVar4 == '(')) {
          *param_2 = (ulonglong)(pcVar4 + 1);
LAB_1801c3618:
          pbVar3 = (byte *)*param_2;
          if ((pbVar3 < (byte *)param_2[1]) && (bVar2 = *pbVar3, bVar2 < 0x80)) {
            *param_2 = (ulonglong)(pbVar3 + 1);
            uVar8 = (ulonglong)bVar2;
          }
          else {
            uVar6 = FUN_1801a6740(param_2,&local_38);
            uVar8 = local_38;
            if (local_30 == '\0') goto LAB_1801c37eb;
          }
          *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 8;
          *(ulonglong *)(param_1 + 0x40) = uVar8;
          pcVar4 = (char *)*param_2;
          if ((pcVar4 < (char *)param_2[1]) && (*pcVar4 == '1')) {
            *param_2 = (ulonglong)(pcVar4 + 1);
LAB_1801c3680:
            if ((int)param_2[1] - (int)*param_2 < 8) {
              uVar6 = FUN_1801a62b0(param_2);
              if ((char)uVar6 == '\0') goto LAB_1801c37eb;
            }
            else {
              local_res10 = *(undefined8 *)*param_2;
              *param_2 = (ulonglong)((undefined8 *)*param_2 + 1);
            }
            *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x10;
            *(undefined8 *)(param_1 + 0x48) = local_res10;
            pcVar4 = (char *)*param_2;
            if ((pcVar4 < (char *)param_2[1]) && (*pcVar4 == ':')) {
              *param_2 = (ulonglong)(pcVar4 + 1);
LAB_1801c36fa:
              *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x20;
              if (*(longlong *)(param_1 + 0x50) == DAT_1802b15e8) {
                FUN_180001ac0(param_1 + 0x50);
              }
              uVar6 = FUN_18019dfe0(param_2);
              if ((char)uVar6 == '\0') goto LAB_1801c37eb;
              pcVar4 = (char *)*param_2;
              if ((pcVar4 < (char *)param_2[1]) && (*pcVar4 == 'B')) {
                *param_2 = (ulonglong)(pcVar4 + 1);
LAB_1801c374b:
                *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x40;
                if (*(longlong *)(param_1 + 0x58) == DAT_1802b15e8) {
                  FUN_180001ac0(param_1 + 0x58);
                }
                uVar6 = FUN_18019dfe0(param_2);
                if ((char)uVar6 == '\0') goto LAB_1801c37eb;
                uVar6 = param_2[1];
                if ((*param_2 == uVar6) &&
                   ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
                    (uVar6 = (ulonglong)(uint)param_2[5], (uint)param_2[3] == (uint)param_2[5])))) {
                  *(undefined4 *)(param_2 + 4) = 0;
                  *(undefined1 *)((longlong)param_2 + 0x24) = 1;
LAB_1801c379f:
                  return CONCAT71((int7)(uVar6 >> 8),1);
                }
              }
            }
          }
        }
      }
    }
    goto LAB_1801c3470;
  case 1:
    if (iVar9 == 0x1a) goto LAB_1801c355a;
    break;
  case 2:
    if (iVar9 == 0x20) goto LAB_1801c35af;
    break;
  case 3:
    if (iVar9 == 0x28) goto LAB_1801c3618;
    break;
  case 4:
    if (iVar9 == 0x31) goto LAB_1801c3680;
    break;
  case 5:
    if (iVar9 == 0x3a) goto LAB_1801c36fa;
    break;
  case 6:
    if (iVar9 == 0x42) goto LAB_1801c374b;
  }
LAB_1801c37b2:
  if (((int)uVar8 == 0) || (uVar6 = uVar8 & 0xffffffffffffff07, (char)uVar6 == '\x04'))
  goto LAB_1801c379f;
  if ((*(byte *)(param_1 + 8) & 1) == 0) {
    uVar6 = FUN_180001be0();
  }
  else {
    uVar6 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
  }
  uVar6 = FUN_1801a2980(param_2,uVar8,uVar6);
  if ((char)uVar6 == '\0') {
LAB_1801c37eb:
    return uVar6 & 0xffffffffffffff00;
  }
  goto LAB_1801c3470;
}

