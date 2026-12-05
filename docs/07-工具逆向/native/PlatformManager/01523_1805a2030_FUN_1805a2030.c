
void FUN_1805a2030(longlong *param_1,undefined8 *param_2,undefined8 *param_3)

{
  longlong lVar1;
  longlong *plVar2;
  longlong lVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong *plVar6;
  undefined8 *puStackX_10;
  
  plVar6 = *(longlong **)*param_1;
  for (; param_2 != param_3; param_2 = (undefined8 *)*param_2) {
    puStackX_10 = param_2;
    if (plVar6 == (longlong *)*param_1) goto code_r0x0001805a20a0;
    func_0x0001805a2b40();
    plVar6 = (longlong *)*plVar6;
  }
code_r0x0001805a20fe:
  plVar2 = (longlong *)*param_1;
  plVar5 = (longlong *)*plVar2;
  if (plVar6 == plVar5) {
    *plVar2 = (longlong)plVar2;
    *(longlong *)(*param_1 + 8) = *param_1;
    param_1[1] = 0;
    if (plVar5 != (longlong *)*param_1) {
      do {
        plVar5 = (longlong *)*plVar5;
        __3_YAXPEAX_Z();
      } while (plVar5 != (longlong *)*param_1);
    }
  }
  else {
    while (plVar6 != plVar2) {
      plVar5 = (longlong *)*plVar6;
      *(longlong **)plVar6[1] = plVar5;
      *(longlong *)(*plVar6 + 8) = plVar6[1];
      param_1[1] = param_1[1] + -1;
      __3_YAXPEAX_Z(plVar6);
      plVar6 = plVar5;
    }
  }
  return;
code_r0x0001805a20a0:
  for (; puStackX_10 != param_3; puStackX_10 = (undefined8 *)*puStackX_10) {
    lVar1 = *param_1;
    lVar3 = FUN_1805a2b50();
    lVar4 = param_1[1];
    if (lVar4 == 0xaaaaaaaaaaaaaa9) {
      lVar4 = __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
    }
    param_1[1] = lVar4 + 1;
    *(longlong *)(lVar1 + 8) = lVar3;
    **(longlong **)(lVar3 + 8) = lVar3;
  }
  goto code_r0x0001805a20fe;
}

