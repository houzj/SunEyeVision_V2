
ulonglong FUN_180582790(undefined8 *param_1,ushort *param_2,ulonglong param_3,ulonglong param_4)

{
  ushort *puVar1;
  ushort *puVar2;
  undefined8 *puVar3;
  ushort *puVar4;
  longlong lVar5;
  int iVar6;
  ushort *puVar7;
  ulonglong uVar8;
  longlong lVar9;
  
  if ((param_4 == 0) && (param_3 <= (ulonglong)param_1[2])) {
    return param_3;
  }
  if (((ulonglong)param_1[2] <= param_3) || (uVar8 = param_1[2] - param_3, uVar8 < param_4)) {
    return 0xffffffffffffffff;
  }
  lVar9 = uVar8 + (1 - param_4);
  puVar3 = param_1;
  if (7 < (ulonglong)param_1[3]) {
    puVar3 = (undefined8 *)*param_1;
  }
  puVar7 = (ushort *)((longlong)puVar3 + param_3 * 2);
  do {
    if (lVar9 != 0) {
      puVar4 = puVar7;
      lVar5 = lVar9;
      do {
        if (*puVar4 == *param_2) goto code_r0x000180582820;
        puVar4 = puVar4 + 1;
        lVar5 = lVar5 + -1;
      } while (lVar5 != 0);
    }
    puVar4 = (ushort *)0x0;
code_r0x000180582820:
    puVar1 = puVar4;
    uVar8 = param_4;
    puVar2 = param_2;
    if (puVar4 == (ushort *)0x0) {
      return 0xffffffffffffffff;
    }
    while( true ) {
      if (uVar8 == 0) goto code_r0x00018058284a;
      if (*puVar1 != *puVar2) break;
      puVar1 = puVar1 + 1;
      uVar8 = uVar8 - 1;
      puVar2 = puVar2 + 1;
    }
    iVar6 = 1;
    if (*puVar1 < *puVar2) {
      iVar6 = -1;
    }
    if (iVar6 == 0) {
code_r0x00018058284a:
      if (7 < (ulonglong)param_1[3]) {
        param_1 = (undefined8 *)*param_1;
      }
      return (longlong)puVar4 - (longlong)param_1 >> 1;
    }
    lVar5 = (longlong)puVar4 - (longlong)puVar7;
    puVar7 = puVar4 + 1;
    lVar9 = lVar9 + (-1 - (lVar5 >> 1));
  } while( true );
}

