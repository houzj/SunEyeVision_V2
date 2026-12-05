
void FUN_1805a9af0(longlong *param_1,undefined8 *param_2,undefined8 *param_3)

{
  longlong lVar1;
  longlong *plVar2;
  longlong lVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong *plVar6;
  undefined8 *puStackX_10;
  
  plVar5 = *(longlong **)*param_1;
  for (; param_2 != param_3; param_2 = (undefined8 *)*param_2) {
    puStackX_10 = param_2;
    if (plVar5 == (longlong *)*param_1) goto code_r0x0001805a9b60;
    FUN_1805a9c80(param_1,plVar5,param_2 + 2);
    plVar5 = (longlong *)*plVar5;
  }
code_r0x0001805a9bbe:
  plVar2 = (longlong *)*param_1;
  plVar6 = (longlong *)*plVar2;
  if (plVar5 == plVar6) {
    *plVar2 = (longlong)plVar2;
    *(longlong *)(*param_1 + 8) = *param_1;
    param_1[1] = 0;
    if (plVar6 != (longlong *)*param_1) {
      do {
        plVar5 = (longlong *)*plVar6;
        if (0xf < (ulonglong)plVar6[6]) {
          __3_YAXPEAX_Z(plVar6[3]);
        }
        plVar6[6] = 0xf;
        plVar6[5] = 0;
        *(undefined1 *)(plVar6 + 3) = 0;
        __3_YAXPEAX_Z(plVar6);
        plVar6 = plVar5;
      } while (plVar5 != (longlong *)*param_1);
    }
  }
  else {
    while (plVar5 != plVar2) {
      plVar6 = (longlong *)*plVar5;
      *(longlong **)plVar5[1] = plVar6;
      *(longlong *)(*plVar5 + 8) = plVar5[1];
      param_1[1] = param_1[1] + -1;
      if (0xf < (ulonglong)plVar5[6]) {
        __3_YAXPEAX_Z(plVar5[3]);
      }
      plVar5[6] = 0xf;
      plVar5[5] = 0;
      *(undefined1 *)(plVar5 + 3) = 0;
      __3_YAXPEAX_Z(plVar5);
      plVar5 = plVar6;
    }
  }
  return;
code_r0x0001805a9b60:
  for (; puStackX_10 != param_3; puStackX_10 = (undefined8 *)*puStackX_10) {
    lVar1 = *param_1;
    lVar3 = FUN_1805a9d20();
    lVar4 = param_1[1];
    if (lVar4 == 0x492492492492491) {
      lVar4 = __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
    }
    param_1[1] = lVar4 + 1;
    *(longlong *)(lVar1 + 8) = lVar3;
    **(longlong **)(lVar3 + 8) = lVar3;
  }
  goto code_r0x0001805a9bbe;
}

