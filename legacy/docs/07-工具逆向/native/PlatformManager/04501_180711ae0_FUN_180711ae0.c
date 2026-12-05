
ulonglong FUN_180711ae0(longlong param_1,ulonglong *param_2)

{
  byte bVar1;
  byte *pbVar2;
  char *pcVar3;
  uint uVar4;
  ulonglong uVar5;
  undefined8 uVar6;
  ulonglong uVar7;
  int iVar8;
  
code_r0x000180711b01:
  pbVar2 = (byte *)*param_2;
  uVar7 = 0;
  if ((byte *)param_2[1] <= pbVar2) {
code_r0x000180711b1f:
    uVar4 = FUN_1806f7cc0(param_2,uVar7);
    uVar7 = (ulonglong)uVar4;
    *(uint *)(param_2 + 4) = uVar4;
    uVar4 = uVar4 - 1;
    uVar5 = (ulonglong)CONCAT31((int3)(uVar4 >> 8),uVar4 < 0x7f);
    if (uVar4 < 0x7f) goto code_r0x000180711b3e;
    goto code_r0x000180711f0e;
  }
  bVar1 = *pbVar2;
  uVar7 = (ulonglong)bVar1;
  if ((char)bVar1 < '\x01') goto code_r0x000180711b1f;
  *(uint *)(param_2 + 4) = (uint)bVar1;
  *param_2 = (ulonglong)(pbVar2 + 1);
code_r0x000180711b3e:
  iVar8 = (int)uVar7;
  uVar4 = (int)(uVar7 >> 3) - 1;
  uVar5 = (ulonglong)uVar4;
  if (9 < uVar4) goto code_r0x000180711f0e;
  uVar5 = (ulonglong)(int)uVar4;
  switch(uVar4) {
  case 0:
    if (iVar8 != 10) break;
    *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
    if (*(longlong *)(param_1 + 0x18) == lRam000000018085ce30) {
      FUN_180571410(param_1 + 0x18);
    }
    uVar7 = FUN_1806ef7b0(param_2,*(undefined8 *)(param_1 + 0x18));
    if ((char)uVar7 == '\0') goto code_r0x000180711f47;
    pcVar3 = (char *)*param_2;
    if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == '\x12')) {
      *param_2 = (ulonglong)(pcVar3 + 1);
code_r0x000180711bba:
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x20;
      if (*(longlong *)(param_1 + 0x30) == lRam000000018085ce30) {
        FUN_180571410(param_1 + 0x30);
      }
      uVar7 = FUN_1806ef7b0(param_2,*(undefined8 *)(param_1 + 0x30));
      if ((char)uVar7 == '\0') goto code_r0x000180711f47;
      pcVar3 = (char *)*param_2;
      if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == '\x18')) {
        *param_2 = (ulonglong)(pcVar3 + 1);
code_r0x000180711c0f:
        uVar7 = FUN_1806f0e00(param_2,param_1 + 0x20);
        if ((char)uVar7 == '\0') goto code_r0x000180711f47;
        *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
        pcVar3 = (char *)*param_2;
        if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == ' ')) {
          *param_2 = (ulonglong)(pcVar3 + 1);
code_r0x000180711c4e:
          pbVar2 = (byte *)*param_2;
          uVar7 = 0;
          if ((pbVar2 < (byte *)param_2[1]) && (uVar7 = (ulonglong)*pbVar2, *pbVar2 < 0x80)) {
            *param_2 = (ulonglong)(pbVar2 + 1);
          }
          else {
            uVar7 = FUN_1806f7de0(param_2,uVar7);
            if ((longlong)uVar7 < 0) goto code_r0x000180711f47;
          }
          iVar8 = (int)uVar7;
          if (iVar8 - 1U < 3) {
            *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 4;
            *(int *)(param_1 + 0x24) = iVar8;
          }
          else {
            if ((*(byte *)(param_1 + 8) & 1) == 0) {
              uVar7 = FUN_180571530();
            }
            else {
              uVar7 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
            }
            FUN_1806f68c0(uVar7,4,(longlong)iVar8);
          }
          pcVar3 = (char *)*param_2;
          if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == '(')) {
            *param_2 = (ulonglong)(pcVar3 + 1);
code_r0x000180711ce2:
            pbVar2 = (byte *)*param_2;
            uVar7 = 0;
            if ((pbVar2 < (byte *)param_2[1]) && (uVar7 = (ulonglong)*pbVar2, *pbVar2 < 0x80)) {
              *param_2 = (ulonglong)(pbVar2 + 1);
            }
            else {
              uVar7 = FUN_1806f7de0(param_2,uVar7);
              if ((longlong)uVar7 < 0) goto code_r0x000180711f47;
            }
            iVar8 = (int)uVar7;
            if (iVar8 - 1U < 0x12) {
              *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 8;
              *(int *)(param_1 + 0x38) = iVar8;
            }
            else {
              if ((*(byte *)(param_1 + 8) & 1) == 0) {
                uVar7 = FUN_180571530();
              }
              else {
                uVar7 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
              }
              FUN_1806f68c0(uVar7,5,(longlong)iVar8);
            }
            pcVar3 = (char *)*param_2;
            if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == '2')) {
              *param_2 = (ulonglong)(pcVar3 + 1);
code_r0x000180711d76:
              *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x10;
              if (*(longlong *)(param_1 + 0x28) == lRam000000018085ce30) {
                FUN_180571410(param_1 + 0x28);
              }
              uVar7 = FUN_1806ef7b0(param_2,*(undefined8 *)(param_1 + 0x28));
              if ((char)uVar7 == '\0') goto code_r0x000180711f47;
              pcVar3 = (char *)*param_2;
              if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == ':')) {
                *param_2 = (ulonglong)(pcVar3 + 1);
code_r0x000180711dcb:
                *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x40;
                if (*(longlong *)(param_1 + 0x40) == lRam000000018085ce30) {
                  FUN_180571410(param_1 + 0x40);
                }
                uVar7 = FUN_1806ef7b0(param_2,*(undefined8 *)(param_1 + 0x40));
                if ((char)uVar7 == '\0') goto code_r0x000180711f47;
                pcVar3 = (char *)*param_2;
                if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == 'B')) {
                  *param_2 = (ulonglong)(pcVar3 + 1);
code_r0x000180711e20:
                  uVar6 = FUN_1806e3da0(param_1);
                  uVar7 = FUN_180706380(param_2,uVar6);
                  if ((char)uVar7 == '\0') goto code_r0x000180711f47;
                  pcVar3 = (char *)*param_2;
                  if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == 'H')) {
                    *param_2 = (ulonglong)(pcVar3 + 1);
code_r0x000180711e62:
                    uVar7 = FUN_1806f0e00(param_2,param_1 + 0x3c);
                    if ((char)uVar7 == '\0') goto code_r0x000180711f47;
                    *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x80;
                    pcVar3 = (char *)*param_2;
                    if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == 'R')) {
                      *param_2 = (ulonglong)(pcVar3 + 1);
code_r0x000180711ea0:
                      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x100;
                      if (*(longlong *)(param_1 + 0x48) == lRam000000018085ce30) {
                        FUN_180571410(param_1 + 0x48);
                      }
                      uVar7 = FUN_1806ef7b0(param_2,*(undefined8 *)(param_1 + 0x48));
                      if ((char)uVar7 == '\0') goto code_r0x000180711f47;
                      uVar5 = param_2[1];
                      if ((*param_2 == uVar5) &&
                         ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
                          (uVar5 = (ulonglong)(uint)param_2[5], (uint)param_2[3] == (uint)param_2[5]
                          )))) {
                        *(undefined4 *)(param_2 + 4) = 0;
                        *(undefined1 *)((longlong)param_2 + 0x24) = 1;
code_r0x000180711ef7:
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
    goto code_r0x000180711b01;
  case 1:
    if (iVar8 == 0x12) goto code_r0x000180711bba;
    break;
  case 2:
    if (iVar8 == 0x18) goto code_r0x000180711c0f;
    break;
  case 3:
    if (iVar8 == 0x20) goto code_r0x000180711c4e;
    break;
  case 4:
    if (iVar8 == 0x28) goto code_r0x000180711ce2;
    break;
  case 5:
    if (iVar8 == 0x32) goto code_r0x000180711d76;
    break;
  case 6:
    if (iVar8 == 0x3a) goto code_r0x000180711dcb;
    break;
  case 7:
    if (iVar8 == 0x42) goto code_r0x000180711e20;
    break;
  case 8:
    if (iVar8 == 0x48) goto code_r0x000180711e62;
    break;
  case 9:
    if (iVar8 == 0x52) goto code_r0x000180711ea0;
  }
code_r0x000180711f0e:
  if (((int)uVar7 == 0) || (uVar5 = uVar7 & 0xffffffffffffff07, (char)uVar5 == '\x04'))
  goto code_r0x000180711ef7;
  if ((*(byte *)(param_1 + 8) & 1) == 0) {
    uVar5 = FUN_180571530();
  }
  else {
    uVar5 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
  }
  uVar7 = FUN_1806f41f0(param_2,uVar7,uVar5);
  if ((char)uVar7 == '\0') {
code_r0x000180711f47:
    return uVar7 & 0xffffffffffffff00;
  }
  goto code_r0x000180711b01;
}

