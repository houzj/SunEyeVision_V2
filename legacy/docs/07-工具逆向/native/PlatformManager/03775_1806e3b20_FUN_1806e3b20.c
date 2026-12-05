
longlong * FUN_1806e3b20(longlong *param_1,longlong *param_2,undefined8 *param_3)

{
  ulonglong uVar1;
  longlong lVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  uint uVar5;
  uint uVar6;
  ulonglong uVar7;
  undefined8 *puVar8;
  longlong *plVar9;
  ulonglong uVar10;
  ulonglong uVar11;
  undefined8 *puStackX_8;
  
  uVar1 = param_1[5];
  uVar7 = FUN_1806c8470();
  uVar7 = uVar7 & uVar1;
  if ((ulonglong)param_1[6] <= uVar7) {
    uVar7 = uVar7 + (-1 - (uVar1 >> 1));
  }
  lVar2 = param_1[2];
  puVar3 = (undefined8 *)*param_1;
  puVar4 = *(undefined8 **)(lVar2 + uVar7 * 0x10);
  puStackX_8 = *(undefined8 **)(lVar2 + uVar7 * 0x10);
  do {
    puVar8 = puVar3;
    if (puVar4 != puVar3) {
      puVar8 = (undefined8 *)**(undefined8 **)(lVar2 + (uVar7 * 2 + 1) * 8);
    }
    if (puStackX_8 == puVar8) {
      *param_2 = (longlong)puVar3;
      return param_2;
    }
    uVar1 = param_3[2];
    plVar9 = puStackX_8 + 2;
    puVar8 = param_3;
    if (0xf < (ulonglong)param_3[3]) {
      puVar8 = (undefined8 *)*param_3;
    }
    uVar11 = puStackX_8[4];
    if (0xf < (ulonglong)puStackX_8[5]) {
      plVar9 = (longlong *)*plVar9;
    }
    uVar10 = uVar1;
    if (uVar11 < uVar1) {
      uVar10 = uVar11;
    }
    uVar6 = 0;
    uVar5 = uVar6;
    if (uVar10 != 0) {
      uVar5 = func_0x00018074660a(plVar9,puVar8);
    }
    if (uVar5 == 0) {
      if (uVar1 <= uVar11) {
        uVar5 = (uint)(uVar11 != uVar1);
        goto code_r0x0001806e3bf9;
      }
    }
    else {
code_r0x0001806e3bf9:
      if (uVar5 == 0) break;
    }
    puStackX_8 = (undefined8 *)*puStackX_8;
  } while( true );
  uVar1 = puStackX_8[4];
  plVar9 = puStackX_8 + 2;
  if (0xf < (ulonglong)puStackX_8[5]) {
    plVar9 = (longlong *)*plVar9;
  }
  uVar7 = param_3[2];
  if (0xf < (ulonglong)param_3[3]) {
    param_3 = (undefined8 *)*param_3;
  }
  uVar11 = uVar1;
  if (uVar7 < uVar1) {
    uVar11 = uVar7;
  }
  if (uVar11 != 0) {
    uVar6 = func_0x00018074660a(param_3,plVar9);
  }
  if (uVar6 == 0) {
    if (uVar1 <= uVar7) {
      uVar6 = (uint)(uVar7 != uVar1);
      goto code_r0x0001806e3c56;
    }
  }
  else {
code_r0x0001806e3c56:
    if (uVar6 == 0) goto code_r0x0001806e3c64;
  }
  puStackX_8 = puVar3;
code_r0x0001806e3c64:
  *param_2 = (longlong)puStackX_8;
  return param_2;
}

