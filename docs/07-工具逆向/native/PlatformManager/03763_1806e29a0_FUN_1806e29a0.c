
longlong * FUN_1806e29a0(longlong *param_1,longlong *param_2,longlong *param_3)

{
  char cVar1;
  char cVar2;
  ulonglong uVar3;
  longlong lVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  ulonglong uVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  char *pcVar10;
  undefined8 *puVar11;
  longlong lVar12;
  
  uVar3 = param_1[5];
  uVar7 = FUN_1806bada0();
  uVar7 = uVar7 & uVar3;
  if ((ulonglong)param_1[6] <= uVar7) {
    uVar7 = uVar7 + (-1 - (uVar3 >> 1));
  }
  lVar4 = param_1[2];
  puVar5 = (undefined8 *)*param_1;
  puVar6 = *(undefined8 **)(lVar4 + uVar7 * 0x10);
  puVar8 = *(undefined8 **)(lVar4 + uVar7 * 0x10);
  lVar4 = lVar4 + uVar7 * 0x10;
  do {
    puVar9 = puVar5;
    if (puVar6 != puVar5) {
      puVar9 = (undefined8 *)**(undefined8 **)(lVar4 + 8);
    }
    if (puVar8 == puVar9) goto code_r0x0001806e2aae;
    pcVar10 = (char *)puVar8[2];
    lVar12 = *param_3 - (longlong)pcVar10;
    do {
      cVar1 = *pcVar10;
      cVar2 = pcVar10[lVar12];
      if (cVar1 != cVar2) break;
      pcVar10 = pcVar10 + 1;
    } while (cVar2 != '\0');
    if (cVar1 == cVar2) break;
    puVar8 = (undefined8 *)*puVar8;
  } while( true );
  puVar9 = puVar8;
  while( true ) {
    puVar11 = puVar5;
    if (puVar6 != puVar5) {
      puVar11 = (undefined8 *)**(undefined8 **)(lVar4 + 8);
    }
    if (puVar9 == puVar11) break;
    pcVar10 = (char *)*param_3;
    do {
      cVar1 = *pcVar10;
      cVar2 = pcVar10[puVar9[2] - *param_3];
      if (cVar1 != cVar2) break;
      pcVar10 = pcVar10 + 1;
    } while (cVar2 != '\0');
    if (cVar1 != cVar2) break;
    puVar9 = (undefined8 *)*puVar9;
  }
  if (puVar8 == puVar9) {
code_r0x0001806e2aae:
    *param_2 = (longlong)puVar5;
    param_2[1] = (longlong)puVar5;
  }
  else {
    *param_2 = (longlong)puVar8;
    param_2[1] = (longlong)puVar9;
  }
  return param_2;
}

