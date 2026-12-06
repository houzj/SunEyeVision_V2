
ulonglong FUN_1801c0070(longlong param_1,ulonglong *param_2)

{
  byte bVar1;
  byte *pbVar2;
  char *pcVar3;
  uint uVar4;
  ulonglong uVar5;
  undefined8 uVar6;
  ulonglong uVar7;
  int iVar8;
  
LAB_1801c0091:
  pbVar2 = (byte *)*param_2;
  uVar7 = 0;
  if ((byte *)param_2[1] <= pbVar2) {
LAB_1801c00af:
    uVar4 = FUN_1801a6440(param_2,uVar7);
    uVar7 = (ulonglong)uVar4;
    *(uint *)(param_2 + 4) = uVar4;
    uVar4 = uVar4 - 1;
    uVar5 = (ulonglong)CONCAT31((int3)(uVar4 >> 8),uVar4 < 0x7f);
    if (uVar4 < 0x7f) goto LAB_1801c00ce;
    goto LAB_1801c049e;
  }
  bVar1 = *pbVar2;
  uVar7 = (ulonglong)bVar1;
  if ((char)bVar1 < '\x01') goto LAB_1801c00af;
  *(uint *)(param_2 + 4) = (uint)bVar1;
  *param_2 = (ulonglong)(pbVar2 + 1);
LAB_1801c00ce:
  iVar8 = (int)uVar7;
  uVar4 = (int)(uVar7 >> 3) - 1;
  uVar5 = (ulonglong)uVar4;
  if (9 < uVar4) goto LAB_1801c049e;
  uVar5 = (ulonglong)(int)uVar4;
  switch(uVar4) {
  case 0:
    if (iVar8 != 10) break;
    *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
    if (*(longlong *)(param_1 + 0x18) == DAT_1802b15e8) {
      FUN_180001ac0(param_1 + 0x18);
    }
    uVar7 = FUN_18019dfe0(param_2,*(undefined8 *)(param_1 + 0x18));
    if ((char)uVar7 == '\0') goto LAB_1801c04d7;
    pcVar3 = (char *)*param_2;
    if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == '\x12')) {
      *param_2 = (ulonglong)(pcVar3 + 1);
LAB_1801c014a:
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x20;
      if (*(longlong *)(param_1 + 0x30) == DAT_1802b15e8) {
        FUN_180001ac0(param_1 + 0x30);
      }
      uVar7 = FUN_18019dfe0(param_2,*(undefined8 *)(param_1 + 0x30));
      if ((char)uVar7 == '\0') goto LAB_1801c04d7;
      pcVar3 = (char *)*param_2;
      if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == '\x18')) {
        *param_2 = (ulonglong)(pcVar3 + 1);
LAB_1801c019f:
        uVar7 = FUN_180007640(param_2,param_1 + 0x20);
        if ((char)uVar7 == '\0') goto LAB_1801c04d7;
        *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
        pcVar3 = (char *)*param_2;
        if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == ' ')) {
          *param_2 = (ulonglong)(pcVar3 + 1);
LAB_1801c01de:
          pbVar2 = (byte *)*param_2;
          uVar7 = 0;
          if ((pbVar2 < (byte *)param_2[1]) && (uVar7 = (ulonglong)*pbVar2, *pbVar2 < 0x80)) {
            *param_2 = (ulonglong)(pbVar2 + 1);
          }
          else {
            uVar7 = FUN_1801a6560(param_2,uVar7);
            if ((longlong)uVar7 < 0) goto LAB_1801c04d7;
          }
          iVar8 = (int)uVar7;
          if (iVar8 - 1U < 3) {
            *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 4;
            *(int *)(param_1 + 0x24) = iVar8;
          }
          else {
            if ((*(byte *)(param_1 + 8) & 1) == 0) {
              uVar7 = FUN_180001be0();
            }
            else {
              uVar7 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
            }
            FUN_1801a5010(uVar7,4,(longlong)iVar8);
          }
          pcVar3 = (char *)*param_2;
          if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == '(')) {
            *param_2 = (ulonglong)(pcVar3 + 1);
LAB_1801c0272:
            pbVar2 = (byte *)*param_2;
            uVar7 = 0;
            if ((pbVar2 < (byte *)param_2[1]) && (uVar7 = (ulonglong)*pbVar2, *pbVar2 < 0x80)) {
              *param_2 = (ulonglong)(pbVar2 + 1);
            }
            else {
              uVar7 = FUN_1801a6560(param_2,uVar7);
              if ((longlong)uVar7 < 0) goto LAB_1801c04d7;
            }
            iVar8 = (int)uVar7;
            if (iVar8 - 1U < 0x12) {
              *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 8;
              *(int *)(param_1 + 0x38) = iVar8;
            }
            else {
              if ((*(byte *)(param_1 + 8) & 1) == 0) {
                uVar7 = FUN_180001be0();
              }
              else {
                uVar7 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
              }
              FUN_1801a5010(uVar7,5,(longlong)iVar8);
            }
            pcVar3 = (char *)*param_2;
            if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == '2')) {
              *param_2 = (ulonglong)(pcVar3 + 1);
LAB_1801c0306:
              *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x10;
              if (*(longlong *)(param_1 + 0x28) == DAT_1802b15e8) {
                FUN_180001ac0(param_1 + 0x28);
              }
              uVar7 = FUN_18019dfe0(param_2,*(undefined8 *)(param_1 + 0x28));
              if ((char)uVar7 == '\0') goto LAB_1801c04d7;
              pcVar3 = (char *)*param_2;
              if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == ':')) {
                *param_2 = (ulonglong)(pcVar3 + 1);
LAB_1801c035b:
                *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x40;
                if (*(longlong *)(param_1 + 0x40) == DAT_1802b15e8) {
                  FUN_180001ac0(param_1 + 0x40);
                }
                uVar7 = FUN_18019dfe0(param_2,*(undefined8 *)(param_1 + 0x40));
                if ((char)uVar7 == '\0') goto LAB_1801c04d7;
                pcVar3 = (char *)*param_2;
                if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == 'B')) {
                  *param_2 = (ulonglong)(pcVar3 + 1);
LAB_1801c03b0:
                  uVar6 = FUN_180192370(param_1);
                  uVar7 = FUN_1801b4b70(param_2,uVar6);
                  if ((char)uVar7 == '\0') goto LAB_1801c04d7;
                  pcVar3 = (char *)*param_2;
                  if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == 'H')) {
                    *param_2 = (ulonglong)(pcVar3 + 1);
LAB_1801c03f2:
                    uVar7 = FUN_180007640(param_2,param_1 + 0x3c);
                    if ((char)uVar7 == '\0') goto LAB_1801c04d7;
                    *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x80;
                    pcVar3 = (char *)*param_2;
                    if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == 'R')) {
                      *param_2 = (ulonglong)(pcVar3 + 1);
LAB_1801c0430:
                      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x100;
                      if (*(longlong *)(param_1 + 0x48) == DAT_1802b15e8) {
                        FUN_180001ac0(param_1 + 0x48);
                      }
                      uVar7 = FUN_18019dfe0(param_2,*(undefined8 *)(param_1 + 0x48));
                      if ((char)uVar7 == '\0') goto LAB_1801c04d7;
                      uVar5 = param_2[1];
                      if ((*param_2 == uVar5) &&
                         ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
                          (uVar5 = (ulonglong)(uint)param_2[5], (uint)param_2[3] == (uint)param_2[5]
                          )))) {
                        *(undefined4 *)(param_2 + 4) = 0;
                        *(undefined1 *)((longlong)param_2 + 0x24) = 1;
LAB_1801c0487:
                        return CONCAT71((int7)(uVar5 >> 8),1);
                      }
                    }
                  }
                }
              }
            }
          }
        }
      }
    }
    goto LAB_1801c0091;
  case 1:
    if (iVar8 == 0x12) goto LAB_1801c014a;
    break;
  case 2:
    if (iVar8 == 0x18) goto LAB_1801c019f;
    break;
  case 3:
    if (iVar8 == 0x20) goto LAB_1801c01de;
    break;
  case 4:
    if (iVar8 == 0x28) goto LAB_1801c0272;
    break;
  case 5:
    if (iVar8 == 0x32) goto LAB_1801c0306;
    break;
  case 6:
    if (iVar8 == 0x3a) goto LAB_1801c035b;
    break;
  case 7:
    if (iVar8 == 0x42) goto LAB_1801c03b0;
    break;
  case 8:
    if (iVar8 == 0x48) goto LAB_1801c03f2;
    break;
  case 9:
    if (iVar8 == 0x52) goto LAB_1801c0430;
  }
LAB_1801c049e:
  if (((int)uVar7 == 0) || (uVar5 = uVar7 & 0xffffffffffffff07, (char)uVar5 == '\x04'))
  goto LAB_1801c0487;
  if ((*(byte *)(param_1 + 8) & 1) == 0) {
    uVar5 = FUN_180001be0();
  }
  else {
    uVar5 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
  }
  uVar7 = FUN_1801a2980(param_2,uVar7,uVar5);
  if ((char)uVar7 == '\0') {
LAB_1801c04d7:
    return uVar7 & 0xffffffffffffff00;
  }
  goto LAB_1801c0091;
}

