
longlong * FUN_1801c8ba0(longlong *param_1,longlong *param_2,uint *param_3,longlong *param_4)

{
  longlong lVar1;
  longlong lVar2;
  longlong *plVar3;
  ldiv_t lVar4;
  int iVar5;
  ulonglong uVar6;
  longlong *plVar7;
  longlong lVar8;
  longlong lVar9;
  int local_res18;
  
  lVar4 = ldiv((*param_3 ^ 0xdeadbeef) & 0x7fffffff,0x1f31d);
  local_res18 = lVar4.quot;
  iVar5 = lVar4.rem * 0x41a7 + local_res18 * -0xb14;
  if (iVar5 < 0) {
    iVar5 = iVar5 + 0x7fffffff;
  }
  uVar6 = (longlong)iVar5 & param_1[5];
  if ((ulonglong)param_1[6] <= uVar6) {
    uVar6 = uVar6 + (-1 - ((ulonglong)param_1[5] >> 1));
  }
  lVar8 = *param_1;
  lVar9 = uVar6 * 0x10;
  lVar1 = param_1[2];
  if ((lVar8 != *(longlong *)(lVar9 + lVar1)) &&
     (lVar8 = **(longlong **)(lVar9 + 8 + lVar1), lVar8 != *(longlong *)(lVar9 + lVar1))) {
    do {
      lVar8 = *(longlong *)(lVar8 + 8);
      if (*(longlong *)(lVar8 + 0x10) == *(longlong *)param_3) {
        *(longlong *)param_4[1] = *param_4;
        *(longlong *)(*param_4 + 8) = param_4[1];
        param_1[1] = param_1[1] + -1;
        operator_delete(param_4);
        *param_2 = lVar8;
        *(undefined1 *)(param_2 + 1) = 0;
        return param_2;
      }
    } while (lVar8 != *(longlong *)(lVar1 + uVar6 * 0x10));
  }
  lVar1 = *param_4;
  if (lVar8 != lVar1) {
    *(longlong *)param_4[1] = lVar1;
    **(longlong **)(lVar1 + 8) = lVar8;
    **(undefined8 **)(lVar8 + 8) = param_4;
    lVar2 = *(longlong *)(lVar8 + 8);
    *(undefined8 *)(lVar8 + 8) = *(undefined8 *)(lVar1 + 8);
    *(longlong *)(lVar1 + 8) = param_4[1];
    param_4[1] = lVar2;
  }
  plVar7 = (longlong *)(param_1[2] + lVar9);
  if (*plVar7 == *param_1) {
    *plVar7 = (longlong)param_4;
    *(longlong **)(lVar9 + 8 + param_1[2]) = param_4;
  }
  else if (*plVar7 == lVar8) {
    *plVar7 = (longlong)param_4;
  }
  else {
    plVar3 = *(longlong **)plVar7[1];
    plVar7[1] = (longlong)plVar3;
    if (plVar3 != param_4) {
      *(undefined8 *)(param_1[2] + 8 + lVar9) =
           *(undefined8 *)(*(longlong *)(param_1[2] + 8 + lVar9) + 8);
    }
  }
  FUN_1801ca450(param_1);
  *param_2 = (longlong)param_4;
  *(undefined1 *)(param_2 + 1) = 1;
  return param_2;
}

