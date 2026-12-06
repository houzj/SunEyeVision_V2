
void FUN_180658210(longlong *param_1,undefined8 *param_2,undefined8 *param_3)

{
  longlong lVar1;
  longlong *plVar2;
  longlong lVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong *plVar6;
  undefined8 *puStackX_10;
  undefined8 uVar7;
  
  uVar7 = 0xfffffffffffffffe;
  plVar5 = *(longlong **)*param_1;
  for (; param_2 != param_3; param_2 = (undefined8 *)*param_2) {
    puStackX_10 = param_2;
    if (plVar5 == (longlong *)*param_1) goto code_r0x000180658280;
    FUN_180658460(param_1,plVar5,param_2 + 2);
    plVar5 = (longlong *)*plVar5;
  }
code_r0x0001806582e1:
  plVar2 = (longlong *)*param_1;
  plVar6 = (longlong *)*plVar2;
  if (plVar5 == plVar6) {
    *plVar2 = (longlong)plVar2;
    *(longlong *)(*param_1 + 8) = *param_1;
    param_1[1] = 0;
    if (plVar6 != (longlong *)*param_1) {
      do {
        plVar5 = (longlong *)*plVar6;
        if (0xf < (ulonglong)plVar6[5]) {
          __3_YAXPEAX_Z(plVar6[2]);
        }
        plVar6[5] = 0xf;
        plVar6[4] = 0;
        *(undefined1 *)(plVar6 + 2) = 0;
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
      if (0xf < (ulonglong)plVar5[5]) {
        __3_YAXPEAX_Z(plVar5[2]);
      }
      plVar5[5] = 0xf;
      plVar5[4] = 0;
      *(undefined1 *)(plVar5 + 2) = 0;
      __3_YAXPEAX_Z(plVar5);
      plVar5 = plVar6;
    }
  }
  return;
code_r0x000180658280:
  for (; puStackX_10 != param_3; puStackX_10 = (undefined8 *)*puStackX_10) {
    lVar1 = *param_1;
    lVar3 = FUN_1805a2d50(param_1,lVar1,*(undefined8 *)(lVar1 + 8),puStackX_10 + 2,uVar7);
    lVar4 = param_1[1];
    if (lVar4 == 0x555555555555554) {
      lVar4 = __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
    }
    param_1[1] = lVar4 + 1;
    *(longlong *)(lVar1 + 8) = lVar3;
    **(longlong **)(lVar3 + 8) = lVar3;
  }
  goto code_r0x0001806582e1;
}

