
longlong * FUN_1806c82f0(longlong *param_1,undefined8 param_2)

{
  longlong lVar1;
  code *pcVar2;
  longlong lVar3;
  longlong *plVar4;
  longlong *plStackX_8;
  undefined8 auStackX_18 [2];
  longlong *aplStack_18 [2];
  
  FUN_1806e3b20(param_1,&plStackX_8,param_2);
  if (plStackX_8 == (longlong *)*param_1) {
    lVar1 = *(longlong *)*param_1;
    auStackX_18[0] = param_2;
    lVar3 = FUN_1806c25e0(param_1,lVar1,*(undefined8 *)(lVar1 + 8),0x18085cdcb,auStackX_18,
                          &plStackX_8);
    if (param_1[1] == 0x492492492492491) {
      __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
      pcVar2 = (code *)swi(3);
      plVar4 = (longlong *)(*pcVar2)();
      return plVar4;
    }
    param_1[1] = param_1[1] + 1;
    *(longlong *)(lVar1 + 8) = lVar3;
    **(longlong **)(lVar3 + 8) = lVar3;
    FUN_1806c2f40(param_1,aplStack_18,*(longlong *)*param_1 + 0x10);
    plStackX_8 = aplStack_18[0];
  }
  return plStackX_8 + 6;
}

