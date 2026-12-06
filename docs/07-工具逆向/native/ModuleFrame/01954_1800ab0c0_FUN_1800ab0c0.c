
undefined8 * FUN_1800ab0c0(longlong *param_1,ushort *param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  ushort *puVar3;
  ushort *puVar4;
  undefined8 *puVar5;
  uint uVar6;
  ulonglong uVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  
  puVar5 = (undefined8 *)*param_1;
  if (*(char *)((longlong)puVar5[1] + 0x19) == '\0') {
    uVar1 = *(ulonglong *)(param_2 + 8);
    puVar8 = (undefined8 *)puVar5[1];
    do {
      puVar3 = (ushort *)(puVar8 + 4);
      puVar4 = param_2;
      if (7 < *(ulonglong *)(param_2 + 0xc)) {
        puVar4 = *(ushort **)param_2;
      }
      uVar2 = puVar8[6];
      if (7 < (ulonglong)puVar8[7]) {
        puVar3 = *(ushort **)puVar3;
      }
      uVar7 = uVar1;
      if (uVar2 < uVar1) {
        uVar7 = uVar2;
      }
      for (; uVar7 != 0; uVar7 = uVar7 - 1) {
        if (*puVar3 != *puVar4) {
          uVar6 = 1;
          if (*puVar3 < *puVar4) {
            uVar6 = 0xffffffff;
          }
          goto LAB_1800ab122;
        }
        puVar3 = puVar3 + 1;
        puVar4 = puVar4 + 1;
      }
      uVar6 = 0;
LAB_1800ab122:
      if (uVar6 == 0) {
        if (uVar1 <= uVar2) {
          uVar6 = (uint)(uVar2 != uVar1);
          goto LAB_1800ab137;
        }
LAB_1800ab167:
        puVar9 = (undefined8 *)puVar8[2];
      }
      else {
LAB_1800ab137:
        if ((int)uVar6 < 0) goto LAB_1800ab167;
        puVar9 = (undefined8 *)*puVar8;
        puVar5 = puVar8;
      }
      puVar8 = puVar9;
    } while (*(char *)((longlong)puVar9 + 0x19) == '\0');
  }
  return puVar5;
}

