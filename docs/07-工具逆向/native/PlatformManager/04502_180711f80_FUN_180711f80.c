
ulonglong FUN_180711f80(longlong param_1,longlong *param_2)

{
  ulonglong *puVar1;
  longlong *plVar2;
  byte bVar3;
  char *pcVar4;
  byte *pbVar5;
  int *piVar6;
  undefined4 uVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  byte *pbVar10;
  undefined8 uVar11;
  uint uVar12;
  int iVar13;
  ulonglong uStack_28;
  char cStack_20;
  ulonglong uStack_18;
  char cStack_10;
  
code_r0x000180711fa0:
  pbVar10 = (byte *)*param_2;
  uVar9 = 0;
  if (pbVar10 < (byte *)param_2[1]) {
    bVar3 = *pbVar10;
    uVar9 = (ulonglong)bVar3;
    uVar12 = (uint)bVar3;
    if ((char)bVar3 < '\x01') {
      if (((byte *)param_2[1] <= pbVar10 + 1) ||
         (bVar3 = pbVar10[1], (~(uint)bVar3 & uVar12) < 0x80)) goto code_r0x000180711fef;
      pbVar10 = pbVar10 + 2;
      uVar12 = (uVar12 - 0x80) + (uint)bVar3 * 0x80;
      uVar9 = (ulonglong)uVar12;
      *param_2 = (longlong)pbVar10;
      *(uint *)(param_2 + 4) = uVar12;
    }
    else {
      pbVar10 = pbVar10 + 1;
      *(uint *)(param_2 + 4) = uVar12;
      *param_2 = (longlong)pbVar10;
    }
code_r0x00018071200c:
    iVar13 = (int)uVar9;
    uVar12 = (uint)(uVar9 >> 3);
    if (uVar12 < 6) {
      if (uVar12 == 5) {
        if (iVar13 == 0x28) {
code_r0x000180712177:
          pbVar10 = (byte *)*param_2;
          if ((pbVar10 < (byte *)param_2[1]) && (bVar3 = *pbVar10, bVar3 < 0x80)) {
            *param_2 = (longlong)(pbVar10 + 1);
            uVar9 = (ulonglong)bVar3;
          }
          else {
            pbVar10 = (byte *)FUN_1806f7fc0(param_2,&uStack_28);
            uVar9 = uStack_28;
            if (cStack_20 == '\0') goto code_r0x00018071243d;
          }
          *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 8;
          *(bool *)(param_1 + 0x51) = uVar9 != 0;
          pcVar4 = (char *)*param_2;
          if ((pcVar4 < (char *)param_2[1]) && (*pcVar4 == '0')) {
            *param_2 = (longlong)(pcVar4 + 1);
code_r0x000180712219:
            pbVar5 = (byte *)*param_2;
            pbVar10 = (byte *)0x0;
            if ((pbVar5 < (byte *)param_2[1]) &&
               (pbVar10 = (byte *)(ulonglong)*pbVar5, *pbVar5 < 0x80)) {
              *param_2 = (longlong)(pbVar5 + 1);
            }
            else {
              pbVar10 = (byte *)FUN_1806f7de0(param_2,pbVar10);
              if ((longlong)pbVar10 < 0) goto code_r0x00018071243d;
            }
            uVar12 = (uint)pbVar10;
            if (uVar12 < 3) {
              *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 4;
              *(uint *)(param_1 + 0x34) = uVar12;
            }
            else {
              if ((*(byte *)(param_1 + 0x20) & 1) == 0) {
                uVar9 = FUN_180571530();
              }
              else {
                uVar9 = *(ulonglong *)(param_1 + 0x20) & 0xfffffffffffffffe;
              }
              FUN_1806f68c0(uVar9,6,(longlong)(int)uVar12);
            }
            pcVar4 = (char *)*param_2;
            if ((pcVar4 < (char *)param_2[1]) && (*pcVar4 == 'P')) {
              *param_2 = (longlong)(pcVar4 + 1);
code_r0x00018071229f:
              pbVar10 = (byte *)*param_2;
              if ((pbVar10 < (byte *)param_2[1]) && (bVar3 = *pbVar10, bVar3 < 0x80)) {
                *param_2 = (longlong)(pbVar10 + 1);
                uVar9 = (ulonglong)bVar3;
              }
              else {
                pbVar10 = (byte *)FUN_1806f7fc0(param_2,&uStack_18);
                uVar9 = uStack_18;
                if (cStack_10 == '\0') goto code_r0x00018071243d;
              }
              *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x20;
              *(bool *)(param_1 + 0x53) = uVar9 != 0;
              if (((1 < (int)param_2[1] - (int)*param_2) &&
                  (pcVar4 = (char *)*param_2, *pcVar4 == -0x46)) && (pcVar4[1] == '>')) {
                pbVar10 = (byte *)(pcVar4 + 2);
                *param_2 = (longlong)pbVar10;
code_r0x000180712310:
                plVar2 = param_2 + 7;
                *(int *)plVar2 = (int)*plVar2 + -1;
                if (-1 < (int)*plVar2) {
                  do {
                    piVar6 = *(int **)(param_1 + 0x48);
                    if (piVar6 == (int *)0x0) {
code_r0x000180712345:
                      func_0x0001806f5760(param_1 + 0x38,*(int *)(param_1 + 0x44) + 1);
code_r0x000180712353:
                      **(int **)(param_1 + 0x48) = **(int **)(param_1 + 0x48) + 1;
                      uVar11 = func_0x000180716000(0,*(undefined8 *)(param_1 + 0x38));
                      *(undefined8 *)
                       (*(longlong *)(param_1 + 0x48) + 8 + (longlong)*(int *)(param_1 + 0x40) * 8)
                           = uVar11;
                      *(int *)(param_1 + 0x40) = *(int *)(param_1 + 0x40) + 1;
                    }
                    else {
                      iVar13 = *(int *)(param_1 + 0x40);
                      if (*piVar6 <= iVar13) {
                        if (*piVar6 == *(int *)(param_1 + 0x44)) goto code_r0x000180712345;
                        goto code_r0x000180712353;
                      }
                      uVar11 = *(undefined8 *)(piVar6 + (longlong)iVar13 * 2 + 2);
                      *(int *)(param_1 + 0x40) = iVar13 + 1;
                    }
                    uVar7 = FUN_1806f7a80(param_2);
                    pbVar10 = (byte *)FUN_180714ec0(uVar11,param_2);
                    if (((char)pbVar10 == '\0') ||
                       (pbVar10 = (byte *)func_0x0001806f75a0(param_2,uVar7), (char)pbVar10 == '\0')
                       ) break;
                    if (((int)param_2[1] - (int)*param_2 < 2) ||
                       ((pcVar4 = (char *)*param_2, *pcVar4 != -0x46 || (pcVar4[1] != '>'))))
                    goto code_r0x0001807123cc;
                    *param_2 = (longlong)(pcVar4 + 2);
                  } while( true );
                }
                goto code_r0x00018071243d;
              }
            }
          }
          goto code_r0x000180711fa0;
        }
      }
      else if (uVar12 == 1) {
        if (iVar13 == 8) {
          pbVar5 = (byte *)*param_2;
          pbVar10 = (byte *)0x0;
          if ((pbVar5 < (byte *)param_2[1]) &&
             (pbVar10 = (byte *)(ulonglong)*pbVar5, *pbVar5 < 0x80)) {
            *param_2 = (longlong)(pbVar5 + 1);
          }
          else {
            pbVar10 = (byte *)FUN_1806f7de0(param_2,pbVar10);
            if ((longlong)pbVar10 < 0) goto code_r0x00018071243d;
          }
          uVar12 = (uint)pbVar10;
          if (uVar12 < 3) {
            *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 1;
            *(uint *)(param_1 + 0x30) = uVar12;
          }
          else {
            if ((*(byte *)(param_1 + 0x20) & 1) == 0) {
              uVar9 = FUN_180571530();
            }
            else {
              uVar9 = *(ulonglong *)(param_1 + 0x20) & 0xfffffffffffffffe;
            }
            FUN_1806f68c0(uVar9,1,(longlong)(int)uVar12);
          }
          pcVar4 = (char *)*param_2;
          if ((pcVar4 < (char *)param_2[1]) && (*pcVar4 == '\x10')) {
            *param_2 = (longlong)(pcVar4 + 1);
code_r0x000180712104:
            pbVar10 = (byte *)FUN_1806f0e50(param_2,param_1 + 0x50);
            if ((char)pbVar10 == '\0') goto code_r0x00018071243d;
            *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 2;
            pcVar4 = (char *)*param_2;
            if ((pcVar4 < (char *)param_2[1]) && (*pcVar4 == '\x18')) {
              *param_2 = (longlong)(pcVar4 + 1);
code_r0x000180712138:
              pbVar10 = (byte *)FUN_1806f0e50(param_2,param_1 + 0x52);
              if ((char)pbVar10 == '\0') goto code_r0x00018071243d;
              *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x10;
              pcVar4 = (char *)*param_2;
              if ((pcVar4 < (char *)param_2[1]) && (*pcVar4 == '(')) {
                *param_2 = (longlong)(pcVar4 + 1);
                goto code_r0x000180712177;
              }
            }
          }
          goto code_r0x000180711fa0;
        }
      }
      else if (uVar12 == 2) {
        if (iVar13 == 0x10) goto code_r0x000180712104;
      }
      else if ((uVar12 == 3) && (iVar13 == 0x18)) goto code_r0x000180712138;
    }
    else if (uVar12 == 6) {
      if (iVar13 == 0x30) goto code_r0x000180712219;
    }
    else if (uVar12 == 10) {
      if (iVar13 == 0x50) goto code_r0x00018071229f;
    }
    else if ((uVar12 == 999) && (iVar13 == 0x1f3a)) goto code_r0x000180712310;
  }
  else {
code_r0x000180711fef:
    uVar12 = FUN_1806f7cc0(param_2,uVar9);
    uVar9 = (ulonglong)uVar12;
    *(uint *)(param_2 + 4) = uVar12;
    uVar12 = uVar12 - 1;
    pbVar10 = (byte *)(ulonglong)CONCAT31((int3)(uVar12 >> 8),uVar12 < 0x3fff);
    if (uVar12 < 0x3fff) goto code_r0x00018071200c;
  }
  if (((uint)uVar9 == 0) ||
     (pbVar10 = (byte *)(uVar9 & 0xffffffffffffff07), (char)pbVar10 == '\x04'))
  goto code_r0x0001807123f9;
  puVar1 = (ulonglong *)(param_1 + 0x20);
  if ((uint)uVar9 < 8000) {
    if ((*(byte *)puVar1 & 1) == 0) {
      uVar11 = FUN_180571530();
      pbVar10 = (byte *)FUN_1806f41f0(param_2,uVar9,uVar11);
    }
    else {
      pbVar10 = (byte *)FUN_1806f41f0(param_2,uVar9,*puVar1 & 0xfffffffffffffffe);
    }
  }
  else {
    if ((*(byte *)puVar1 & 1) == 0) {
      uVar8 = FUN_180571530();
    }
    else {
      uVar8 = *puVar1 & 0xfffffffffffffffe;
    }
    pbVar10 = (byte *)FUN_18072d370(param_1 + 8,uVar9,param_2,uRam000000018085cf90,uVar8);
  }
  if ((char)pbVar10 == '\0') {
code_r0x00018071243d:
    return (ulonglong)pbVar10 & 0xffffffffffffff00;
  }
  goto code_r0x000180711fa0;
code_r0x0001807123cc:
  pbVar10 = (byte *)param_2[1];
  *(int *)(param_2 + 7) = (int)param_2[7] + 1;
  if (((byte *)*param_2 == pbVar10) &&
     ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
      (pbVar10 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
      *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
    *(undefined4 *)(param_2 + 4) = 0;
    *(undefined1 *)((longlong)param_2 + 0x24) = 1;
code_r0x0001807123f9:
    return CONCAT71((int7)((ulonglong)pbVar10 >> 8),1);
  }
  goto code_r0x000180711fa0;
}

