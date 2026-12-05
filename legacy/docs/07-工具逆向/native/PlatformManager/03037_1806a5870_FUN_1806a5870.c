
/* WARNING: Removing unreachable block (ram,0x0001806a5927) */
/* WARNING: Removing unreachable block (ram,0x0001806a59c8) */

longlong * FUN_1806a5870(longlong *param_1,longlong *param_2,undefined8 *param_3)

{
  ulonglong uVar1;
  ulonglong uVar2;
  uint uVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  longlong *plVar7;
  undefined8 *puVar8;
  ulonglong uVar9;
  ulonglong uVar10;
  undefined8 *puVar11;
  undefined8 *puStackX_8;
  
  puVar11 = (undefined8 *)*param_1;
  puVar6 = (undefined8 *)puVar11[1];
  puStackX_8 = puVar11;
  if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
    uVar1 = param_3[2];
    uVar10 = param_3[3];
    puVar8 = puVar6;
    do {
      plVar7 = puVar8 + 4;
      puVar5 = param_3;
      if (0xf < uVar10) {
        puVar5 = (undefined8 *)*param_3;
      }
      uVar2 = puVar8[6];
      plVar4 = plVar7;
      if (0xf < (ulonglong)puVar8[7]) {
        plVar4 = (longlong *)*plVar7;
      }
      uVar9 = uVar1;
      if (uVar2 < uVar1) {
        uVar9 = uVar2;
      }
      if (uVar9 == 0) {
        uVar3 = 0;
      }
      else {
        uVar3 = func_0x00018074660a(plVar4,puVar5);
        uVar10 = param_3[3];
      }
      if (uVar3 == 0) {
        if (uVar1 <= uVar2) {
          uVar3 = (uint)(uVar2 != uVar1);
          goto code_r0x0001806a5909;
        }
code_r0x0001806a597d:
        puVar5 = (undefined8 *)puVar8[2];
      }
      else {
code_r0x0001806a5909:
        if ((int)uVar3 < 0) goto code_r0x0001806a597d;
        if (*(char *)((longlong)puVar11 + 0x19) != '\0') {
          if (0xf < (ulonglong)puVar8[7]) {
            plVar7 = (longlong *)*plVar7;
          }
          puVar5 = param_3;
          if (0xf < uVar10) {
            puVar5 = (undefined8 *)*param_3;
          }
          uVar9 = uVar2;
          if (uVar1 < uVar2) {
            uVar9 = uVar1;
          }
          if (uVar9 == 0) {
            uVar3 = 0;
          }
          else {
            uVar3 = func_0x00018074660a(puVar5,plVar7);
            uVar10 = param_3[3];
          }
          if (uVar3 == 0) {
            if (uVar2 <= uVar1) {
              uVar3 = (uint)(uVar1 != uVar2);
              goto code_r0x0001806a596c;
            }
          }
          else {
code_r0x0001806a596c:
            if (-1 < (int)uVar3) goto code_r0x0001806a5973;
          }
          puVar11 = puVar8;
        }
code_r0x0001806a5973:
        puVar5 = (undefined8 *)*puVar8;
        puStackX_8 = puVar8;
      }
      puVar8 = puVar5;
    } while (*(char *)((longlong)puVar5 + 0x19) == '\0');
  }
  if (*(char *)((longlong)puVar11 + 0x19) == '\0') {
    puVar6 = (undefined8 *)*puVar11;
  }
  if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
    uVar1 = param_3[2];
    uVar10 = param_3[3];
    puVar8 = puVar11;
    do {
      puVar11 = puVar6;
      uVar2 = puVar11[6];
      plVar7 = puVar11 + 4;
      if (0xf < (ulonglong)puVar11[7]) {
        plVar7 = (longlong *)*plVar7;
      }
      puVar6 = param_3;
      if (0xf < uVar10) {
        puVar6 = (undefined8 *)*param_3;
      }
      uVar9 = uVar2;
      if (uVar1 < uVar2) {
        uVar9 = uVar1;
      }
      if (uVar9 == 0) {
        uVar3 = 0;
      }
      else {
        uVar3 = func_0x00018074660a(puVar6,plVar7);
      }
      if (uVar3 == 0) {
        if (uVar2 <= uVar1) {
          uVar3 = (uint)(uVar1 != uVar2);
          goto code_r0x0001806a5a05;
        }
code_r0x0001806a5a0f:
        puVar6 = (undefined8 *)*puVar11;
      }
      else {
code_r0x0001806a5a05:
        if ((int)uVar3 < 0) goto code_r0x0001806a5a0f;
        puVar6 = (undefined8 *)puVar11[2];
        puVar11 = puVar8;
      }
      puVar8 = puVar11;
    } while (*(char *)((longlong)puVar6 + 0x19) == '\0');
  }
  param_2[1] = (longlong)puVar11;
  *param_2 = (longlong)puStackX_8;
  return param_2;
}

