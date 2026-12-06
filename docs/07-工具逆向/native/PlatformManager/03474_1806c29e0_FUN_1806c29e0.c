
longlong * FUN_1806c29e0(longlong *param_1,longlong *param_2,longlong *param_3,longlong *param_4)

{
  int iVar1;
  longlong lVar2;
  longlong lVar3;
  longlong *plVar4;
  ulonglong uVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  longlong lVar8;
  
  iVar1 = (int)param_3[1];
  lVar2 = *param_3;
  uVar5 = lVar2 * 0xffff + (longlong)iVar1 & param_1[5];
  if ((ulonglong)param_1[6] <= uVar5) {
    uVar5 = uVar5 + (-1 - ((ulonglong)param_1[5] >> 1));
  }
  puVar7 = (undefined8 *)*param_1;
  lVar8 = uVar5 * 0x10;
  lVar3 = param_1[2];
  if ((puVar7 != *(undefined8 **)(lVar8 + lVar3)) &&
     (puVar7 = (undefined8 *)**(longlong **)(lVar8 + 8 + lVar3),
     puVar7 != *(undefined8 **)(lVar8 + lVar3))) {
    do {
      puVar7 = (undefined8 *)puVar7[1];
      if ((lVar2 == puVar7[2]) && (iVar1 == *(int *)(puVar7 + 3))) {
        if ((puVar7[2] == lVar2) && (*(int *)(puVar7 + 3) == iVar1)) {
          *(longlong *)param_4[1] = *param_4;
          *(longlong *)(*param_4 + 8) = param_4[1];
          param_1[1] = param_1[1] + -1;
          func_0x000180745cac(param_4);
          *param_2 = (longlong)puVar7;
          *(undefined1 *)(param_2 + 1) = 0;
          return param_2;
        }
        puVar7 = (undefined8 *)*puVar7;
        break;
      }
    } while (puVar7 != *(undefined8 **)(lVar3 + uVar5 * 0x10));
  }
  puVar6 = (undefined8 *)*param_4;
  if (puVar7 != puVar6) {
    *(undefined8 **)param_4[1] = puVar6;
    *(undefined8 **)puVar6[1] = puVar7;
    *(longlong **)puVar7[1] = param_4;
    lVar2 = puVar7[1];
    puVar7[1] = puVar6[1];
    puVar6[1] = param_4[1];
    param_4[1] = lVar2;
  }
  puVar6 = (undefined8 *)(param_1[2] + lVar8);
  if ((undefined8 *)*puVar6 == (undefined8 *)*param_1) {
    *puVar6 = param_4;
    *(longlong **)(param_1[2] + 8 + lVar8) = param_4;
  }
  else if ((undefined8 *)*puVar6 == puVar7) {
    *puVar6 = param_4;
  }
  else {
    plVar4 = *(longlong **)puVar6[1];
    puVar6[1] = plVar4;
    if (plVar4 != param_4) {
      *(undefined8 *)(param_1[2] + 8 + lVar8) =
           *(undefined8 *)(*(longlong *)(param_1[2] + 8 + lVar8) + 8);
    }
  }
  FUN_1806df0b0(param_1);
  *param_2 = (longlong)param_4;
  *(undefined1 *)(param_2 + 1) = 1;
  return param_2;
}

