
longlong * FUN_1806e3a00(longlong *param_1,longlong *param_2,longlong *param_3)

{
  char cVar1;
  char cVar2;
  ulonglong uVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  undefined8 *puVar6;
  char *pcVar7;
  longlong lVar8;
  longlong lVar9;
  undefined8 *puStackX_8;
  
  uVar3 = param_1[5];
  uVar5 = FUN_1806c83c0();
  uVar5 = uVar5 & uVar3;
  if ((ulonglong)param_1[6] <= uVar5) {
    uVar5 = uVar5 + (-1 - (uVar3 >> 1));
  }
  lVar9 = param_1[2];
  puVar4 = (undefined8 *)*param_1;
  puStackX_8 = *(undefined8 **)(lVar9 + uVar5 * 0x10);
  do {
    puVar6 = puVar4;
    if (*(undefined8 **)(lVar9 + uVar5 * 0x10) != puVar4) {
      puVar6 = (undefined8 *)**(undefined8 **)(lVar9 + uVar5 * 0x10 + 8);
    }
    if (puStackX_8 == puVar6) {
      *param_2 = (longlong)puVar4;
      return param_2;
    }
    if (puStackX_8[2] == *param_3) {
      pcVar7 = (char *)puStackX_8[3];
      lVar8 = param_3[1] - (longlong)pcVar7;
      do {
        cVar1 = *pcVar7;
        cVar2 = pcVar7[lVar8];
        if (cVar1 != cVar2) break;
        pcVar7 = pcVar7 + 1;
      } while (cVar2 != '\0');
      if (cVar1 == cVar2) break;
    }
    puStackX_8 = (undefined8 *)*puStackX_8;
  } while( true );
  if (*param_3 == puStackX_8[2]) {
    pcVar7 = (char *)param_3[1];
    lVar9 = puStackX_8[3] - (longlong)pcVar7;
    do {
      cVar1 = *pcVar7;
      cVar2 = pcVar7[lVar9];
      if (cVar1 != cVar2) break;
      pcVar7 = pcVar7 + 1;
    } while (cVar2 != '\0');
    if (cVar1 == cVar2) goto code_r0x0001806e3af4;
  }
  puStackX_8 = puVar4;
code_r0x0001806e3af4:
  *param_2 = (longlong)puStackX_8;
  return param_2;
}

