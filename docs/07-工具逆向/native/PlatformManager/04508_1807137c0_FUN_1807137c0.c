
ulonglong FUN_1807137c0(longlong param_1,longlong *param_2)

{
  ulonglong *puVar1;
  longlong *plVar2;
  byte bVar3;
  int iVar4;
  int *piVar5;
  char *pcVar6;
  undefined4 uVar7;
  ulonglong uVar8;
  byte *pbVar9;
  undefined8 uVar10;
  ulonglong uVar11;
  uint uVar12;
  int iVar13;
  ulonglong uStack_48;
  char cStack_40;
  ulonglong uStack_38;
  char cStack_30;
  ulonglong uStack_28;
  char cStack_20;
  ulonglong uStack_18;
  char cStack_10;
  
code_r0x0001807137e0:
  pbVar9 = (byte *)*param_2;
  uVar11 = 0;
  if (pbVar9 < (byte *)param_2[1]) {
    bVar3 = *pbVar9;
    uVar11 = (ulonglong)bVar3;
    uVar12 = (uint)bVar3;
    if ((char)bVar3 < '\x01') {
      if (((byte *)param_2[1] <= pbVar9 + 1) || (bVar3 = pbVar9[1], (~(uint)bVar3 & uVar12) < 0x80))
      goto code_r0x00018071382f;
      pbVar9 = pbVar9 + 2;
      uVar12 = (uVar12 - 0x80) + (uint)bVar3 * 0x80;
      uVar11 = (ulonglong)uVar12;
      *param_2 = (longlong)pbVar9;
      *(uint *)(param_2 + 4) = uVar12;
    }
    else {
      pbVar9 = pbVar9 + 1;
      *(uint *)(param_2 + 4) = uVar12;
      *param_2 = (longlong)pbVar9;
    }
code_r0x00018071384c:
    iVar13 = (int)uVar11;
    iVar4 = (int)(uVar11 >> 3);
    if (iVar4 == 1) {
      if (iVar13 == 8) {
        pbVar9 = (byte *)*param_2;
        if ((pbVar9 < (byte *)param_2[1]) && (bVar3 = *pbVar9, bVar3 < 0x80)) {
          *param_2 = (longlong)(pbVar9 + 1);
          uVar11 = (ulonglong)bVar3;
        }
        else {
          pbVar9 = (byte *)FUN_1806f7fc0(param_2,&uStack_48);
          uVar11 = uStack_48;
          if (cStack_40 == '\0') goto code_r0x000180713b9f;
        }
        *(bool *)(param_1 + 0x48) = uVar11 != 0;
        *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 1;
        pcVar6 = (char *)*param_2;
        if ((pcVar6 < (char *)param_2[1]) && (*pcVar6 == '\x10')) {
          *param_2 = (longlong)(pcVar6 + 1);
code_r0x000180713935:
          pbVar9 = (byte *)*param_2;
          if ((pbVar9 < (byte *)param_2[1]) && (bVar3 = *pbVar9, bVar3 < 0x80)) {
            *param_2 = (longlong)(pbVar9 + 1);
            uVar11 = (ulonglong)bVar3;
          }
          else {
            pbVar9 = (byte *)FUN_1806f7fc0(param_2,&uStack_38);
            uVar11 = uStack_38;
            if (cStack_30 == '\0') goto code_r0x000180713b9f;
          }
          *(bool *)(param_1 + 0x49) = uVar11 != 0;
          *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 2;
          pcVar6 = (char *)*param_2;
          if ((pcVar6 < (char *)param_2[1]) && (*pcVar6 == '\x18')) {
            *param_2 = (longlong)(pcVar6 + 1);
code_r0x000180713999:
            pbVar9 = (byte *)*param_2;
            if ((pbVar9 < (byte *)param_2[1]) && (bVar3 = *pbVar9, bVar3 < 0x80)) {
              *param_2 = (longlong)(pbVar9 + 1);
              uVar11 = (ulonglong)bVar3;
            }
            else {
              pbVar9 = (byte *)FUN_1806f7fc0(param_2,&uStack_28);
              uVar11 = uStack_28;
              if (cStack_20 == '\0') goto code_r0x000180713b9f;
            }
            *(bool *)(param_1 + 0x4a) = uVar11 != 0;
            *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 4;
            pcVar6 = (char *)*param_2;
            if ((pcVar6 < (char *)param_2[1]) && (*pcVar6 == '8')) {
              *param_2 = (longlong)(pcVar6 + 1);
code_r0x0001807139fd:
              pbVar9 = (byte *)*param_2;
              if ((pbVar9 < (byte *)param_2[1]) && (bVar3 = *pbVar9, bVar3 < 0x80)) {
                *param_2 = (longlong)(pbVar9 + 1);
                uVar11 = (ulonglong)bVar3;
              }
              else {
                pbVar9 = (byte *)FUN_1806f7fc0(param_2,&uStack_18);
                uVar11 = uStack_18;
                if (cStack_10 == '\0') goto code_r0x000180713b9f;
              }
              *(bool *)(param_1 + 0x4b) = uVar11 != 0;
              *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 8;
              if (((1 < (int)param_2[1] - (int)*param_2) &&
                  (pcVar6 = (char *)*param_2, *pcVar6 == -0x46)) && (pcVar6[1] == '>')) {
                pbVar9 = (byte *)(pcVar6 + 2);
                *param_2 = (longlong)pbVar9;
code_r0x000180713a70:
                plVar2 = param_2 + 7;
                *(int *)plVar2 = (int)*plVar2 + -1;
                if (-1 < (int)*plVar2) {
                  do {
                    piVar5 = *(int **)(param_1 + 0x40);
                    if (piVar5 == (int *)0x0) {
code_r0x000180713aa7:
                      func_0x0001806f5760(param_1 + 0x30,*(int *)(param_1 + 0x3c) + 1);
code_r0x000180713ab6:
                      **(int **)(param_1 + 0x40) = **(int **)(param_1 + 0x40) + 1;
                      uVar10 = func_0x000180716000(0,*(undefined8 *)(param_1 + 0x30));
                      *(undefined8 *)
                       (*(longlong *)(param_1 + 0x40) + 8 + (longlong)*(int *)(param_1 + 0x38) * 8)
                           = uVar10;
                      *(int *)(param_1 + 0x38) = *(int *)(param_1 + 0x38) + 1;
                    }
                    else {
                      iVar4 = *(int *)(param_1 + 0x38);
                      if (*piVar5 <= iVar4) {
                        if (*piVar5 == *(int *)(param_1 + 0x3c)) goto code_r0x000180713aa7;
                        goto code_r0x000180713ab6;
                      }
                      uVar10 = *(undefined8 *)(piVar5 + (longlong)iVar4 * 2 + 2);
                      *(int *)(param_1 + 0x38) = iVar4 + 1;
                    }
                    uVar7 = FUN_1806f7a80(param_2);
                    pbVar9 = (byte *)FUN_180714ec0(uVar10,param_2);
                    if (((char)pbVar9 == '\0') ||
                       (pbVar9 = (byte *)func_0x0001806f75a0(param_2,uVar7), (char)pbVar9 == '\0'))
                    break;
                    if (((int)param_2[1] - (int)*param_2 < 2) ||
                       ((pcVar6 = (char *)*param_2, *pcVar6 != -0x46 || (pcVar6[1] != '>'))))
                    goto code_r0x000180713b2e;
                    *param_2 = (longlong)(pcVar6 + 2);
                  } while( true );
                }
                goto code_r0x000180713b9f;
              }
            }
          }
        }
        goto code_r0x0001807137e0;
      }
    }
    else if (iVar4 == 2) {
      if (iVar13 == 0x10) goto code_r0x000180713935;
    }
    else {
      if (iVar4 == 3) {
        if (iVar13 != 0x18) goto code_r0x000180713876;
        goto code_r0x000180713999;
      }
      if (iVar4 == 7) {
        if (iVar13 == 0x38) goto code_r0x0001807139fd;
      }
      else if ((iVar4 == 999) && (iVar13 == 0x1f3a)) goto code_r0x000180713a70;
    }
  }
  else {
code_r0x00018071382f:
    uVar12 = FUN_1806f7cc0(param_2,uVar11);
    uVar11 = (ulonglong)uVar12;
    *(uint *)(param_2 + 4) = uVar12;
    uVar12 = uVar12 - 1;
    pbVar9 = (byte *)(ulonglong)CONCAT31((int3)(uVar12 >> 8),uVar12 < 0x3fff);
    if (uVar12 < 0x3fff) goto code_r0x00018071384c;
  }
code_r0x000180713876:
  if (((uint)uVar11 == 0) ||
     (pbVar9 = (byte *)(uVar11 & 0xffffffffffffff07), (char)pbVar9 == '\x04'))
  goto code_r0x000180713b5b;
  puVar1 = (ulonglong *)(param_1 + 0x20);
  if ((uint)uVar11 < 8000) {
    if ((*(byte *)puVar1 & 1) == 0) {
      uVar10 = FUN_180571530();
      pbVar9 = (byte *)FUN_1806f41f0(param_2,uVar11,uVar10);
    }
    else {
      pbVar9 = (byte *)FUN_1806f41f0(param_2,uVar11,*puVar1 & 0xfffffffffffffffe);
    }
  }
  else {
    if ((*(byte *)puVar1 & 1) == 0) {
      uVar8 = FUN_180571530();
    }
    else {
      uVar8 = *puVar1 & 0xfffffffffffffffe;
    }
    pbVar9 = (byte *)FUN_18072d370(param_1 + 8,uVar11,param_2,uRam000000018085cf10,uVar8);
  }
  if ((char)pbVar9 == '\0') {
code_r0x000180713b9f:
    return (ulonglong)pbVar9 & 0xffffffffffffff00;
  }
  goto code_r0x0001807137e0;
code_r0x000180713b2e:
  pbVar9 = (byte *)param_2[1];
  *(int *)(param_2 + 7) = (int)param_2[7] + 1;
  if (((byte *)*param_2 == pbVar9) &&
     ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
      (pbVar9 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
      *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
    *(undefined4 *)(param_2 + 4) = 0;
    *(undefined1 *)((longlong)param_2 + 0x24) = 1;
code_r0x000180713b5b:
    return CONCAT71((int7)((ulonglong)pbVar9 >> 8),1);
  }
  goto code_r0x0001807137e0;
}

