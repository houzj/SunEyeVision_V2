
undefined8 * FUN_18064c670(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  undefined8 uVar4;
  ulonglong uVar5;
  ushort *puVar6;
  ushort *puVar7;
  int iVar8;
  undefined8 *puVar9;
  
  puVar9 = (undefined8 *)*param_1;
  puVar1 = puVar9 + (ulonglong)*(uint *)(param_1 + 1) * 5;
  if (puVar9 != puVar1) {
    uVar3 = param_3[1];
    do {
      puVar7 = (ushort *)*puVar9;
      uVar2 = puVar9[1];
      uVar5 = uVar3;
      puVar6 = (ushort *)*param_3;
      if (uVar2 < uVar3) {
        uVar5 = uVar2;
      }
      for (; uVar5 != 0; uVar5 = uVar5 - 1) {
        if (*puVar7 != *puVar6) {
          iVar8 = 1;
          if (*puVar7 < *puVar6) {
            iVar8 = -1;
          }
          goto code_r0x00018064c700;
        }
        puVar7 = puVar7 + 1;
        puVar6 = puVar6 + 1;
      }
      iVar8 = 0;
code_r0x00018064c700:
      if (iVar8 == 0) {
        if (uVar2 == uVar3) {
code_r0x00018064c755:
          uVar4 = puVar9[3];
          *param_2 = puVar9[2];
          param_2[1] = uVar4;
          param_2[2] = puVar9[4];
          return param_2;
        }
        iVar8 = 1;
        if (uVar2 < uVar3) {
          iVar8 = -1;
        }
        if (iVar8 == 0) goto code_r0x00018064c755;
      }
      puVar9 = puVar9 + 5;
    } while (puVar9 != puVar1);
  }
  *(undefined4 *)param_2 = 0;
  *(undefined4 *)(param_2 + 2) = 0;
  return param_2;
}

