
void FUN_1806e2520(longlong *param_1,ulonglong param_2)

{
  longlong lVar1;
  longlong lVar2;
  code *pcVar3;
  ulonglong uVar4;
  longlong lVar5;
  undefined1 auStackX_10 [8];
  longlong lStackX_18;
  undefined8 uVar6;
  
  if (param_2 <= (ulonglong)(param_1[2] - param_1[1] >> 4)) {
    return;
  }
  lVar5 = param_1[1] - *param_1 >> 4;
  if (param_2 <= 0xfffffffffffffffU - lVar5) {
    param_2 = lVar5 + param_2;
    uVar4 = param_1[2] - *param_1 >> 4;
    if (0xfffffffffffffff - (uVar4 >> 1) < uVar4) {
      uVar4 = 0;
      if (param_2 != 0) {
        uVar4 = param_2;
      }
    }
    else {
      uVar4 = uVar4 + (uVar4 >> 1);
      if (uVar4 < param_2) {
        uVar4 = param_2;
      }
    }
    uVar6 = 0xfffffffffffffffe;
    lVar5 = 0;
    lStackX_18 = 0;
    if ((uVar4 != 0) &&
       ((0xfffffffffffffff < uVar4 ||
        (lVar5 = func_0x000180745d1e(uVar4 << 4), lStackX_18 = lVar5, lVar5 == 0)))) {
      lVar5 = lStackX_18;
      __Xbad_alloc_std__YAXXZ();
    }
    FUN_1806c68e0(*param_1,param_1[1],lVar5,auStackX_10,0,auStackX_10[0],uVar6);
    lVar1 = *param_1;
    lVar2 = param_1[1];
    if (lVar1 != 0) {
      func_0x000180745cac();
    }
    param_1[2] = uVar4 * 0x10 + lVar5;
    param_1[1] = (lVar2 - lVar1 & 0xfffffffffffffff0U) + lVar5;
    *param_1 = lVar5;
    return;
  }
  __Xlength_error_std__YAXPEBD_Z(&UNK_1807c9fb0);
  pcVar3 = (code *)swi(3);
  (*pcVar3)();
  return;
}

