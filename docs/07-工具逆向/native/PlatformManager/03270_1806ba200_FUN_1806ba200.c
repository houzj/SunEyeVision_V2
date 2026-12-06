
longlong * FUN_1806ba200(longlong *param_1,longlong *param_2,undefined8 *param_3,longlong *param_4)

{
  char cVar1;
  char cVar2;
  ulonglong uVar3;
  char *pcVar4;
  longlong *plVar5;
  ulonglong uVar6;
  char *pcVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  longlong lVar10;
  longlong lVar11;
  
  uVar3 = param_1[5];
  uVar6 = FUN_1806bada0(param_1,param_3,param_3,param_4,0xfffffffffffffffe);
  uVar6 = uVar6 & uVar3;
  if ((ulonglong)param_1[6] <= uVar6) {
    uVar6 = uVar6 + (-1 - (uVar3 >> 1));
  }
  puVar9 = (undefined8 *)*param_1;
  lVar11 = uVar6 * 0x10;
  lVar10 = param_1[2];
  if ((puVar9 != *(undefined8 **)(lVar11 + lVar10)) &&
     (puVar9 = (undefined8 *)**(longlong **)(lVar11 + 8 + lVar10),
     puVar9 != *(undefined8 **)(lVar11 + lVar10))) {
    pcVar4 = (char *)*param_3;
    do {
      puVar9 = (undefined8 *)puVar9[1];
      pcVar7 = pcVar4;
      do {
        cVar1 = *pcVar7;
        cVar2 = pcVar7[puVar9[2] - (longlong)pcVar4];
        if (cVar1 != cVar2) break;
        pcVar7 = pcVar7 + 1;
      } while (cVar2 != '\0');
      if (cVar1 == cVar2) {
        pcVar7 = (char *)puVar9[2];
        lVar10 = (longlong)pcVar4 - (longlong)pcVar7;
        goto code_r0x0001806ba2d0;
      }
    } while (puVar9 != *(undefined8 **)(lVar10 + uVar6 * 0x10));
  }
  goto code_r0x0001806ba31f;
  while (pcVar7 = pcVar7 + 1, cVar2 != '\0') {
code_r0x0001806ba2d0:
    cVar1 = *pcVar7;
    cVar2 = pcVar7[lVar10];
    if (cVar1 != cVar2) break;
  }
  if (cVar1 == cVar2) {
    *(longlong *)param_4[1] = *param_4;
    *(longlong *)(*param_4 + 8) = param_4[1];
    param_1[1] = param_1[1] + -1;
    func_0x000180745cac();
    *param_2 = (longlong)puVar9;
    *(undefined1 *)(param_2 + 1) = 0;
    return param_2;
  }
  puVar9 = (undefined8 *)*puVar9;
code_r0x0001806ba31f:
  puVar8 = (undefined8 *)*param_4;
  if (puVar9 != puVar8) {
    *(undefined8 **)param_4[1] = puVar8;
    *(undefined8 **)puVar8[1] = puVar9;
    *(longlong **)puVar9[1] = param_4;
    lVar10 = puVar9[1];
    puVar9[1] = puVar8[1];
    puVar8[1] = param_4[1];
    param_4[1] = lVar10;
  }
  puVar8 = (undefined8 *)(param_1[2] + lVar11);
  if ((undefined8 *)*puVar8 == (undefined8 *)*param_1) {
    *puVar8 = param_4;
    *(longlong **)(param_1[2] + 8 + lVar11) = param_4;
  }
  else if ((undefined8 *)*puVar8 == puVar9) {
    *puVar8 = param_4;
  }
  else {
    plVar5 = *(longlong **)puVar8[1];
    puVar8[1] = plVar5;
    if (plVar5 != param_4) {
      *(undefined8 *)(param_1[2] + 8 + lVar11) =
           *(undefined8 *)(*(longlong *)(param_1[2] + 8 + lVar11) + 8);
    }
  }
  FUN_1806bf1e0(param_1);
  *param_2 = (longlong)param_4;
  *(undefined1 *)(param_2 + 1) = 1;
  return param_2;
}

