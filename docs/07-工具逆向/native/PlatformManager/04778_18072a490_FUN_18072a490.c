
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18072a490(undefined8 *param_1,undefined8 *param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  char cVar3;
  char cVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  char *pcVar8;
  char *pcVar9;
  longlong lVar10;
  char *pcVar11;
  undefined1 auStack_a8 [32];
  undefined1 auStack_88 [4];
  undefined4 uStack_84;
  undefined8 uStack_80;
  undefined8 auStack_78 [3];
  ulonglong uStack_60;
  undefined1 auStack_58 [56];
  ulonglong uStack_20;
  
  uStack_80 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  if (param_1[2] == 0) {
    auStack_88[0] = 0;
    uVar5 = FUN_180700a50(auStack_78,param_1);
    uVar6 = func_0x0001806e5510(auStack_58,2,&UNK_180770fe0,0x414);
    uVar6 = FUN_1806e5700(uVar6,&UNK_180771080);
    uVar5 = FUN_1806e5640(uVar6,uVar5);
    func_0x0001806e5630(auStack_88,uVar5);
    FUN_1806e55d0(auStack_58);
    if (0xf < uStack_60) {
      func_0x000180745cac(auStack_78[0]);
    }
  }
  else {
    uVar2 = param_2[2];
    uVar1 = uVar2 + param_1[2];
    if (((((ulonglong)param_2[3] < uVar1) && (uVar2 <= uVar1)) && (param_2[3] != uVar1)) &&
       (cVar3 = FUN_180578080(param_2,uVar1,1), cVar3 != '\0')) {
      param_2[2] = uVar2;
      puVar7 = param_2;
      if (0xf < (ulonglong)param_2[3]) {
        puVar7 = (undefined8 *)*param_2;
      }
      *(undefined1 *)((longlong)puVar7 + uVar2) = 0;
    }
    puVar7 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar7 = (undefined8 *)*param_1;
    }
    pcVar11 = (char *)((longlong)puVar7 + 1);
    cVar3 = *pcVar11;
    while (cVar3 != '\0') {
      if ((cVar3 == '\\') && (pcVar9 = pcVar11 + 1, *pcVar9 != '\0')) {
        cVar3 = *pcVar9;
        if ((byte)(cVar3 - 0x30U) < 8) {
          if ((byte)(cVar3 - 0x30U) < 10) {
            cVar3 = cVar3 + -0x30;
          }
          else if ((byte)(cVar3 + 0x9fU) < 0x1a) {
            cVar3 = cVar3 + -0x57;
          }
          else if ((byte)(cVar3 + 0xbfU) < 0x1a) {
            cVar3 = cVar3 + -0x37;
          }
          else {
            cVar3 = -1;
          }
          pcVar11 = pcVar11 + 2;
          if ((byte)(*pcVar11 - 0x30U) < 8) {
            cVar4 = *pcVar11;
            if ((byte)(cVar4 - 0x30U) < 10) {
              cVar4 = cVar4 + -0x30;
            }
            else if ((byte)(cVar4 + 0x9fU) < 0x1a) {
              cVar4 = cVar4 + -0x57;
            }
            else if ((byte)(cVar4 + 0xbfU) < 0x1a) {
              cVar4 = cVar4 + -0x37;
            }
            else {
              cVar4 = -1;
            }
            cVar3 = cVar4 + cVar3 * '\b';
            pcVar9 = pcVar11;
          }
          pcVar8 = pcVar9 + 1;
          pcVar11 = pcVar9;
          if ((byte)(*pcVar8 - 0x30U) < 8) {
            cVar4 = *pcVar8;
            if ((byte)(cVar4 - 0x30U) < 10) {
              cVar4 = cVar4 + -0x30;
            }
            else if ((byte)(cVar4 + 0x9fU) < 0x1a) {
              cVar4 = cVar4 + -0x57;
            }
            else if ((byte)(cVar4 + 0xbfU) < 0x1a) {
              cVar4 = cVar4 + -0x37;
            }
            else {
              cVar4 = -1;
            }
            cVar3 = cVar4 + cVar3 * '\b';
            pcVar11 = pcVar8;
          }
        }
        else {
          if (cVar3 != 'x') {
            pcVar11 = pcVar9;
            if ((cVar3 + 0xabU & 0xdf) == 0) {
              pcVar8 = (char *)FUN_180729a70(pcVar9,&uStack_84);
              if (pcVar8 == pcVar9) {
                func_0x0001806526a0(param_2);
              }
              else {
                FUN_180728e00(uStack_84);
                pcVar11 = pcVar8 + -1;
              }
            }
            else {
              func_0x00018072aa20();
              func_0x0001806526a0(param_2);
            }
            goto code_r0x00018072a832;
          }
          cVar3 = '\0';
          pcVar11 = pcVar11 + 2;
          cVar4 = *pcVar11;
          if ((((byte)(cVar4 - 0x30U) < 10) || ((byte)(cVar4 + 0x9fU) < 6)) ||
             ((byte)(cVar4 + 0xbfU) < 6)) {
            cVar3 = *pcVar11;
            pcVar9 = pcVar11;
            if ((byte)(cVar3 - 0x30U) < 10) {
              cVar3 = cVar3 + -0x30;
            }
            else if ((byte)(cVar3 + 0x9fU) < 0x1a) {
              cVar3 = cVar3 + -0x57;
            }
            else if ((byte)(cVar3 + 0xbfU) < 0x1a) {
              cVar3 = cVar3 + -0x37;
            }
            else {
              cVar3 = -1;
            }
          }
          pcVar8 = pcVar9 + 1;
          cVar4 = *pcVar8;
          if ((((byte)(cVar4 - 0x30U) < 10) || ((byte)(cVar4 + 0x9fU) < 6)) ||
             (pcVar11 = pcVar9, (byte)(cVar4 + 0xbfU) < 6)) {
            cVar4 = *pcVar8;
            if ((byte)(cVar4 - 0x30U) < 10) {
              cVar4 = cVar4 + -0x30;
            }
            else if ((byte)(cVar4 + 0x9fU) < 0x1a) {
              cVar4 = cVar4 + -0x57;
            }
            else if ((byte)(cVar4 + 0xbfU) < 0x1a) {
              cVar4 = cVar4 + -0x37;
            }
            else {
              cVar4 = -1;
            }
            cVar3 = cVar3 * '\x10' + cVar4;
            pcVar11 = pcVar8;
          }
        }
        puVar7 = param_2;
        if (0xf < (ulonglong)param_2[3]) {
          puVar7 = (undefined8 *)*param_2;
        }
        lVar10 = (longlong)puVar7 + param_2[2];
        puVar7 = param_2;
        if (0xf < (ulonglong)param_2[3]) {
          puVar7 = (undefined8 *)*param_2;
        }
        if (lVar10 != 0) {
          lVar10 = lVar10 - (longlong)puVar7;
        }
code_r0x00018072a824:
        FUN_1806526f0(param_2,lVar10,1,cVar3);
      }
      else {
        pcVar9 = (char *)func_0x0001806c82d0(param_1,0);
        if ((cVar3 != *pcVar9) || (pcVar11[1] != '\0')) {
          puVar7 = param_2;
          if (0xf < (ulonglong)param_2[3]) {
            puVar7 = (undefined8 *)*param_2;
          }
          lVar10 = param_2[2] + (longlong)puVar7;
          puVar7 = param_2;
          if (0xf < (ulonglong)param_2[3]) {
            puVar7 = (undefined8 *)*param_2;
          }
          if (lVar10 != 0) {
            lVar10 = lVar10 - (longlong)puVar7;
          }
          goto code_r0x00018072a824;
        }
      }
code_r0x00018072a832:
      pcVar11 = pcVar11 + 1;
      cVar3 = *pcVar11;
    }
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_a8);
  return;
}

