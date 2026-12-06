
longlong FUN_1806e25b0(longlong *param_1,ulonglong param_2)

{
  longlong lVar1;
  code *pcVar2;
  longlong lVar3;
  ulonglong uVar4;
  longlong lVar5;
  undefined1 auStackX_10 [8];
  longlong lStackX_18;
  undefined8 uVar6;
  
  lVar5 = param_1[2] - param_1[1];
  if (param_2 <= (ulonglong)(lVar5 / 0x1c)) {
    return lVar5 * 0x4924924924924925;
  }
  lVar5 = (param_1[1] - *param_1) / 0x1c;
  if (0x924924924924924U - lVar5 < param_2) {
    __Xlength_error_std__YAXPEBD_Z(&UNK_1807c9fb0);
    pcVar2 = (code *)swi(3);
    lVar5 = (*pcVar2)();
    return lVar5;
  }
  uVar4 = func_0x0001806df710(param_1,lVar5 + param_2);
  uVar6 = 0xfffffffffffffffe;
  lVar5 = 0;
  lStackX_18 = 0;
  if (uVar4 != 0) {
    if (uVar4 < 0x924924924924925) {
      lVar5 = func_0x000180745d1e(uVar4 * 0x1c);
      lStackX_18 = lVar5;
      if (lVar5 != 0) goto code_r0x0001806e1d75;
    }
    lVar5 = lStackX_18;
    __Xbad_alloc_std__YAXXZ();
  }
code_r0x0001806e1d75:
  FUN_1806c6920(*param_1,param_1[1],lVar5,auStackX_10,0,auStackX_10[0],uVar6);
  lVar3 = *param_1;
  lVar1 = param_1[1];
  if (lVar3 != 0) {
    func_0x000180745cac();
  }
  param_1[2] = uVar4 * 0x1c + lVar5;
  lVar3 = ((lVar1 - lVar3) / 0x1c) * 0x1c + lVar5;
  param_1[1] = lVar3;
  *param_1 = lVar5;
  return lVar3;
}

