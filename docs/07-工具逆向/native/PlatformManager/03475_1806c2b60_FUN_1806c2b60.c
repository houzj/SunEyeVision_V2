
longlong * FUN_1806c2b60(longlong *param_1,longlong *param_2,longlong *param_3,longlong *param_4)

{
  char cVar1;
  char cVar2;
  ulonglong uVar3;
  longlong *plVar4;
  ulonglong uVar5;
  char *pcVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  longlong lVar9;
  longlong lVar10;
  longlong lVar11;
  
  uVar3 = param_1[5];
  uVar5 = FUN_1806c83c0(param_1,param_3,param_3,param_4,0xfffffffffffffffe);
  uVar5 = uVar5 & uVar3;
  if ((ulonglong)param_1[6] <= uVar5) {
    uVar5 = uVar5 + (-1 - (uVar3 >> 1));
  }
  puVar8 = (undefined8 *)*param_1;
  lVar11 = uVar5 * 0x10;
  lVar10 = param_1[2];
  if ((puVar8 != *(undefined8 **)(lVar11 + lVar10)) &&
     (puVar8 = (undefined8 *)**(longlong **)(lVar11 + 8 + lVar10),
     puVar8 != *(undefined8 **)(lVar11 + lVar10))) {
    do {
      puVar8 = (undefined8 *)puVar8[1];
      if (*param_3 == puVar8[2]) {
        pcVar6 = (char *)param_3[1];
        lVar9 = puVar8[3] - (longlong)pcVar6;
        do {
          cVar1 = *pcVar6;
          cVar2 = pcVar6[lVar9];
          if (cVar1 != cVar2) break;
          pcVar6 = pcVar6 + 1;
        } while (cVar2 != '\0');
        if (cVar1 == cVar2) {
          if (puVar8[2] != *param_3) goto code_r0x0001806c2c8a;
          pcVar6 = (char *)puVar8[3];
          lVar10 = param_3[1] - (longlong)pcVar6;
          goto code_r0x0001806c2c40;
        }
      }
    } while (puVar8 != *(undefined8 **)(lVar10 + uVar5 * 0x10));
  }
  goto code_r0x0001806c2c99;
  while (pcVar6 = pcVar6 + 1, cVar2 != '\0') {
code_r0x0001806c2c40:
    cVar1 = *pcVar6;
    cVar2 = pcVar6[lVar10];
    if (cVar1 != cVar2) break;
  }
  if (cVar1 == cVar2) {
    *(longlong *)param_4[1] = *param_4;
    *(longlong *)(*param_4 + 8) = param_4[1];
    param_1[1] = param_1[1] + -1;
    func_0x000180745cac();
    *param_2 = (longlong)puVar8;
    *(undefined1 *)(param_2 + 1) = 0;
    return param_2;
  }
code_r0x0001806c2c8a:
  puVar8 = (undefined8 *)*puVar8;
code_r0x0001806c2c99:
  puVar7 = (undefined8 *)*param_4;
  if (puVar8 != puVar7) {
    *(undefined8 **)param_4[1] = puVar7;
    *(undefined8 **)puVar7[1] = puVar8;
    *(longlong **)puVar8[1] = param_4;
    lVar10 = puVar8[1];
    puVar8[1] = puVar7[1];
    puVar7[1] = param_4[1];
    param_4[1] = lVar10;
  }
  puVar7 = (undefined8 *)(param_1[2] + lVar11);
  if ((undefined8 *)*puVar7 == (undefined8 *)*param_1) {
    *puVar7 = param_4;
    *(longlong **)(param_1[2] + 8 + lVar11) = param_4;
  }
  else if ((undefined8 *)*puVar7 == puVar8) {
    *puVar7 = param_4;
  }
  else {
    plVar4 = *(longlong **)puVar7[1];
    puVar7[1] = plVar4;
    if (plVar4 != param_4) {
      *(undefined8 *)(param_1[2] + 8 + lVar11) =
           *(undefined8 *)(*(longlong *)(param_1[2] + 8 + lVar11) + 8);
    }
  }
  FUN_1806df170(param_1);
  *param_2 = (longlong)param_4;
  *(undefined1 *)(param_2 + 1) = 1;
  return param_2;
}

