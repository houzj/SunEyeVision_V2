
ulonglong FUN_180714ec0(longlong param_1,ulonglong *param_2)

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
  undefined8 uStackX_10;
  ulonglong uStack_48;
  char cStack_40;
  ulonglong uStack_38;
  char cStack_30;
  
code_r0x000180714ee0:
  pbVar3 = (byte *)*param_2;
  uVar8 = 0;
  if ((byte *)param_2[1] <= pbVar3) {
code_r0x000180714efd:
    uVar5 = FUN_1806f7cc0(param_2,uVar8);
    uVar8 = (ulonglong)uVar5;
    *(uint *)(param_2 + 4) = uVar5;
    uVar5 = uVar5 - 1;
    uVar6 = (ulonglong)CONCAT31((int3)(uVar5 >> 8),uVar5 < 0x7f);
    if (uVar5 < 0x7f) goto code_r0x000180714f1c;
    goto code_r0x000180715222;
  }
  bVar2 = *pbVar3;
  uVar8 = (ulonglong)bVar2;
  if ((char)bVar2 < '\x01') goto code_r0x000180714efd;
  *(uint *)(param_2 + 4) = (uint)bVar2;
  *param_2 = (ulonglong)(pbVar3 + 1);
code_r0x000180714f1c:
  iVar9 = (int)uVar8;
  uVar5 = (int)(uVar8 >> 3) - 2;
  uVar6 = (ulonglong)uVar5;
  if (6 < uVar5) goto code_r0x000180715222;
  uVar6 = (ulonglong)(int)uVar5;
  switch(uVar5) {
  case 0:
    if (iVar9 != 0x12) break;
    puVar1 = param_2 + 7;
    *(int *)puVar1 = (int)*puVar1 + -1;
    if ((int)*puVar1 < 0) goto code_r0x00018071525b;
    while( true ) {
      uVar7 = FUN_180705060(param_1 + 0x18,0);
      FUN_1806f7a80(param_2);
      uVar6 = FUN_180715290(uVar7,param_2);
      if (((char)uVar6 == '\0') || (uVar6 = func_0x0001806f75a0(param_2), (char)uVar6 == '\0'))
      goto code_r0x00018071525b;
      pcVar4 = (char *)*param_2;
      if (((char *)param_2[1] <= pcVar4) || (*pcVar4 != '\x12')) break;
      *param_2 = (ulonglong)(pcVar4 + 1);
    }
    *(int *)(param_2 + 7) = (int)param_2[7] + 1;
    if ((pcVar4 < (char *)param_2[1]) && (*pcVar4 == '\x1a')) {
      *param_2 = (ulonglong)(pcVar4 + 1);
code_r0x000180714fca:
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
      if (*(longlong *)(param_1 + 0x30) == lRam000000018085ce30) {
        FUN_180571410(param_1 + 0x30);
      }
      uVar6 = FUN_1806ef7b0(param_2);
      if ((char)uVar6 == '\0') goto code_r0x00018071525b;
      pcVar4 = (char *)*param_2;
      if ((pcVar4 < (char *)param_2[1]) && (*pcVar4 == ' ')) {
        *param_2 = (ulonglong)(pcVar4 + 1);
code_r0x00018071501f:
        if (((byte *)*param_2 < (byte *)param_2[1]) && (bVar2 = *(byte *)*param_2, bVar2 < 0x80)) {
          *(ulonglong *)(param_1 + 0x38) = (ulonglong)bVar2;
          *param_2 = *param_2 + 1;
        }
        else {
          FUN_1806f7fc0(param_2);
          *(ulonglong *)(param_1 + 0x38) = uStack_48;
          uVar6 = uStack_48;
          if (cStack_40 == '\0') goto code_r0x00018071525b;
        }
        *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 4;
        pcVar4 = (char *)*param_2;
        if ((pcVar4 < (char *)param_2[1]) && (*pcVar4 == '(')) {
          *param_2 = (ulonglong)(pcVar4 + 1);
code_r0x000180715088:
          pbVar3 = (byte *)*param_2;
          if ((pbVar3 < (byte *)param_2[1]) && (bVar2 = *pbVar3, bVar2 < 0x80)) {
            *param_2 = (ulonglong)(pbVar3 + 1);
            uVar8 = (ulonglong)bVar2;
          }
          else {
            uVar6 = FUN_1806f7fc0(param_2,&uStack_38);
            uVar8 = uStack_38;
            if (cStack_30 == '\0') goto code_r0x00018071525b;
          }
          *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 8;
          *(ulonglong *)(param_1 + 0x40) = uVar8;
          pcVar4 = (char *)*param_2;
          if ((pcVar4 < (char *)param_2[1]) && (*pcVar4 == '1')) {
            *param_2 = (ulonglong)(pcVar4 + 1);
code_r0x0001807150f0:
            if ((int)param_2[1] - (int)*param_2 < 8) {
              uVar6 = FUN_1806f7b40(param_2);
              if ((char)uVar6 == '\0') goto code_r0x00018071525b;
            }
            else {
              uStackX_10 = *(undefined8 *)*param_2;
              *param_2 = (ulonglong)((undefined8 *)*param_2 + 1);
            }
            *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x10;
            *(undefined8 *)(param_1 + 0x48) = uStackX_10;
            pcVar4 = (char *)*param_2;
            if ((pcVar4 < (char *)param_2[1]) && (*pcVar4 == ':')) {
              *param_2 = (ulonglong)(pcVar4 + 1);
code_r0x00018071516a:
              *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x20;
              if (*(longlong *)(param_1 + 0x50) == lRam000000018085ce30) {
                FUN_180571410(param_1 + 0x50);
              }
              uVar6 = FUN_1806ef7b0(param_2);
              if ((char)uVar6 == '\0') goto code_r0x00018071525b;
              pcVar4 = (char *)*param_2;
              if ((pcVar4 < (char *)param_2[1]) && (*pcVar4 == 'B')) {
                *param_2 = (ulonglong)(pcVar4 + 1);
code_r0x0001807151bb:
                *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x40;
                if (*(longlong *)(param_1 + 0x58) == lRam000000018085ce30) {
                  FUN_180571410(param_1 + 0x58);
                }
                uVar6 = FUN_1806ef7b0(param_2);
                if ((char)uVar6 == '\0') goto code_r0x00018071525b;
                uVar6 = param_2[1];
                if ((*param_2 == uVar6) &&
                   ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
                    (uVar6 = (ulonglong)(uint)param_2[5], (uint)param_2[3] == (uint)param_2[5])))) {
                  *(undefined4 *)(param_2 + 4) = 0;
                  *(undefined1 *)((longlong)param_2 + 0x24) = 1;
code_r0x00018071520f:
                  return CONCAT71((int7)(uVar6 >> 8),1);
                }
              }
            }
          }
        }
      }
    }
    goto code_r0x000180714ee0;
  case 1:
    if (iVar9 == 0x1a) goto code_r0x000180714fca;
    break;
  case 2:
    if (iVar9 == 0x20) goto code_r0x00018071501f;
    break;
  case 3:
    if (iVar9 == 0x28) goto code_r0x000180715088;
    break;
  case 4:
    if (iVar9 == 0x31) goto code_r0x0001807150f0;
    break;
  case 5:
    if (iVar9 == 0x3a) goto code_r0x00018071516a;
    break;
  case 6:
    if (iVar9 == 0x42) goto code_r0x0001807151bb;
  }
code_r0x000180715222:
  if (((int)uVar8 == 0) || (uVar6 = uVar8 & 0xffffffffffffff07, (char)uVar6 == '\x04'))
  goto code_r0x00018071520f;
  if ((*(byte *)(param_1 + 8) & 1) == 0) {
    uVar6 = FUN_180571530();
  }
  else {
    uVar6 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
  }
  uVar6 = FUN_1806f41f0(param_2,uVar8,uVar6);
  if ((char)uVar6 == '\0') {
code_r0x00018071525b:
    return uVar6 & 0xffffffffffffff00;
  }
  goto code_r0x000180714ee0;
}

