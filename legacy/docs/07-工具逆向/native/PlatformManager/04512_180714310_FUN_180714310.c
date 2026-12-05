
ulonglong FUN_180714310(longlong param_1,ulonglong *param_2)

{
  ulonglong *puVar1;
  byte bVar2;
  int iVar3;
  byte *pbVar4;
  int *piVar5;
  char *pcVar6;
  uint uVar7;
  undefined4 uVar8;
  undefined8 uVar9;
  ulonglong uVar10;
  ulonglong uVar11;
  
code_r0x000180714330:
  do {
    pbVar4 = (byte *)*param_2;
    uVar10 = 0;
    if (pbVar4 < (byte *)param_2[1]) {
      bVar2 = *pbVar4;
      uVar10 = (ulonglong)bVar2;
      uVar7 = (uint)bVar2;
      if ((char)bVar2 < '\x01') {
        if (((byte *)param_2[1] <= pbVar4 + 1) || (bVar2 = pbVar4[1], (~(uint)bVar2 & uVar7) < 0x80)
           ) goto code_r0x00018071437f;
        uVar7 = (uVar7 - 0x80) + (uint)bVar2 * 0x80;
        uVar10 = (ulonglong)uVar7;
        *param_2 = (ulonglong)(pbVar4 + 2);
        *(uint *)(param_2 + 4) = uVar7;
      }
      else {
        *(uint *)(param_2 + 4) = uVar7;
        *param_2 = (ulonglong)(pbVar4 + 1);
      }
code_r0x0001807143a0:
      uVar7 = (uint)uVar10 & 0xfffffff8;
      uVar11 = (ulonglong)uVar7;
      if ((uVar7 == 0x1f38) && ((uint)uVar10 == 0x1f3a)) {
        puVar1 = param_2 + 7;
        *(int *)puVar1 = (int)*puVar1 + -1;
        uVar10 = 0x1f38;
        if (-1 < (int)*puVar1) {
          do {
            piVar5 = *(int **)(param_1 + 0x40);
            if (piVar5 == (int *)0x0) {
code_r0x0001807143ec:
              func_0x0001806f5760(param_1 + 0x30,*(int *)(param_1 + 0x3c) + 1);
code_r0x0001807143fb:
              **(int **)(param_1 + 0x40) = **(int **)(param_1 + 0x40) + 1;
              uVar9 = func_0x000180716000(0,*(undefined8 *)(param_1 + 0x30));
              *(undefined8 *)
               (*(longlong *)(param_1 + 0x40) + 8 + (longlong)*(int *)(param_1 + 0x38) * 8) = uVar9;
              *(int *)(param_1 + 0x38) = *(int *)(param_1 + 0x38) + 1;
            }
            else {
              iVar3 = *(int *)(param_1 + 0x38);
              if (*piVar5 <= iVar3) {
                if (*piVar5 == *(int *)(param_1 + 0x3c)) goto code_r0x0001807143ec;
                goto code_r0x0001807143fb;
              }
              uVar9 = *(undefined8 *)(piVar5 + (longlong)iVar3 * 2 + 2);
              *(int *)(param_1 + 0x38) = iVar3 + 1;
            }
            uVar8 = FUN_1806f7a80(param_2);
            uVar10 = FUN_180714ec0(uVar9,param_2);
            if (((char)uVar10 == '\0') ||
               (uVar10 = func_0x0001806f75a0(param_2,uVar8), (char)uVar10 == '\0')) break;
            if (((int)param_2[1] - (int)*param_2 < 2) ||
               ((pcVar6 = (char *)*param_2, *pcVar6 != -0x46 || (pcVar6[1] != '>'))))
            goto code_r0x000180714473;
            *param_2 = (ulonglong)(pcVar6 + 2);
          } while( true );
        }
        goto code_r0x00018071450a;
      }
    }
    else {
code_r0x00018071437f:
      uVar7 = FUN_1806f7cc0(param_2,uVar10);
      uVar10 = (ulonglong)uVar7;
      *(uint *)(param_2 + 4) = uVar7;
      uVar7 = uVar7 - 1;
      uVar11 = (ulonglong)CONCAT31((int3)(uVar7 >> 8),uVar7 < 0x3fff);
      if (uVar7 < 0x3fff) goto code_r0x0001807143a0;
    }
    if (((uint)uVar10 == 0) || (uVar11 = uVar10 & 0xffffffffffffff07, (char)uVar11 == '\x04'))
    goto code_r0x0001807144a0;
    puVar1 = (ulonglong *)(param_1 + 0x20);
    if ((uint)uVar10 < 8000) {
      if ((*(byte *)puVar1 & 1) == 0) {
        uVar9 = FUN_180571530();
        uVar10 = FUN_1806f41f0(param_2,uVar10,uVar9);
      }
      else {
        uVar10 = FUN_1806f41f0(param_2,uVar10,*puVar1 & 0xfffffffffffffffe);
      }
    }
    else {
      if ((*(byte *)puVar1 & 1) == 0) {
        uVar11 = FUN_180571530();
      }
      else {
        uVar11 = *puVar1 & 0xfffffffffffffffe;
      }
      uVar10 = FUN_18072d370(param_1 + 8,uVar10,param_2,uRam000000018085ced0,uVar11);
    }
    if ((char)uVar10 == '\0') {
code_r0x00018071450a:
      return uVar10 & 0xffffffffffffff00;
    }
  } while( true );
code_r0x000180714473:
  uVar11 = param_2[1];
  *(int *)(param_2 + 7) = (int)param_2[7] + 1;
  if ((*param_2 == uVar11) &&
     ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
      (uVar11 = (ulonglong)(uint)param_2[5], (uint)param_2[3] == (uint)param_2[5])))) {
    *(undefined4 *)(param_2 + 4) = 0;
    *(undefined1 *)((longlong)param_2 + 0x24) = 1;
code_r0x0001807144a0:
    return CONCAT71((int7)(uVar11 >> 8),1);
  }
  goto code_r0x000180714330;
}

