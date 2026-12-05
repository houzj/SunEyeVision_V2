
longlong * FUN_1806e3900(longlong *param_1,longlong *param_2,longlong *param_3)

{
  char cVar1;
  char cVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  undefined8 *puVar5;
  char *pcVar6;
  undefined8 *puVar7;
  longlong lVar8;
  longlong lVar9;
  undefined8 *puStackX_8;
  
  uVar3 = param_1[5];
  uVar4 = FUN_1806bada0();
  uVar4 = uVar4 & uVar3;
  if ((ulonglong)param_1[6] <= uVar4) {
    uVar4 = uVar4 + (-1 - (uVar3 >> 1));
  }
  lVar9 = param_1[2];
  puStackX_8 = (undefined8 *)*param_1;
  puVar7 = *(undefined8 **)(lVar9 + uVar4 * 0x10);
  do {
    puVar5 = puStackX_8;
    if (*(undefined8 **)(lVar9 + uVar4 * 0x10) != puStackX_8) {
      puVar5 = (undefined8 *)**(undefined8 **)(lVar9 + uVar4 * 0x10 + 8);
    }
    if (puVar7 == puVar5) {
      *param_2 = (longlong)puStackX_8;
      return param_2;
    }
    pcVar6 = (char *)puVar7[2];
    lVar8 = *param_3 - (longlong)pcVar6;
    do {
      cVar1 = *pcVar6;
      cVar2 = pcVar6[lVar8];
      if (cVar1 != cVar2) break;
      pcVar6 = pcVar6 + 1;
    } while (cVar2 != '\0');
    if (cVar1 == cVar2) break;
    puVar7 = (undefined8 *)*puVar7;
  } while( true );
  pcVar6 = (char *)*param_3;
  lVar9 = puVar7[2] - (longlong)pcVar6;
  do {
    cVar1 = *pcVar6;
    cVar2 = pcVar6[lVar9];
    if (cVar1 != cVar2) break;
    pcVar6 = pcVar6 + 1;
  } while (cVar2 != '\0');
  if (cVar1 == cVar2) {
    puStackX_8 = puVar7;
  }
  *param_2 = (longlong)puStackX_8;
  return param_2;
}

