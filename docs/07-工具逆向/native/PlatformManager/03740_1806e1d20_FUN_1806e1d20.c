
void FUN_1806e1d20(longlong *param_1,ulonglong param_2)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  undefined1 auStackX_10 [8];
  longlong lStackX_18;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  lVar3 = 0;
  lStackX_18 = 0;
  if (param_2 != 0) {
    if (param_2 < 0x924924924924925) {
      lVar3 = func_0x000180745d1e(param_2 * 0x1c);
      lStackX_18 = lVar3;
      if (lVar3 != 0) goto code_r0x0001806e1d75;
    }
    lVar3 = lStackX_18;
    __Xbad_alloc_std__YAXXZ();
  }
code_r0x0001806e1d75:
  FUN_1806c6920(*param_1,param_1[1],lVar3,auStackX_10,0,auStackX_10[0],uVar4);
  lVar1 = *param_1;
  lVar2 = param_1[1];
  if (lVar1 != 0) {
    func_0x000180745cac();
  }
  param_1[2] = param_2 * 0x1c + lVar3;
  param_1[1] = ((lVar2 - lVar1) / 0x1c) * 0x1c + lVar3;
  *param_1 = lVar3;
  return;
}

