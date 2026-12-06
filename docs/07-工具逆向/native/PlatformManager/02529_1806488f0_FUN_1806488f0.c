
void FUN_1806488f0(longlong *param_1)

{
  longlong lVar1;
  longlong lVar2;
  code *pcVar3;
  longlong lVar4;
  ulonglong uVar5;
  longlong lVar6;
  ulonglong uVar7;
  
  if (param_1[2] - param_1[1] >> 4 != 0) {
    return;
  }
  lVar6 = param_1[1] - *param_1 >> 4;
  if (lVar6 == 0xfffffffffffffff) {
    __Xlength_error_std__YAXPEBD_Z(&UNK_1807c9fb0);
    pcVar3 = (code *)swi(3);
    (*pcVar3)();
    return;
  }
  uVar7 = lVar6 + 1;
  uVar5 = param_1[2] - *param_1 >> 4;
  if (0xfffffffffffffff - (uVar5 >> 1) < uVar5) {
    uVar5 = 0;
    if (uVar7 != 0) {
      uVar5 = uVar7;
    }
  }
  else {
    uVar5 = uVar5 + (uVar5 >> 1);
    if (uVar5 < uVar7) {
      uVar5 = uVar7;
    }
  }
  lVar6 = 0;
  if ((uVar5 != 0) &&
     ((0xfffffffffffffff < uVar5 || (lVar6 = __2_YAPEAX_K_Z(uVar5 << 4), lVar6 == 0)))) {
    __Xbad_alloc_std__YAXXZ();
    pcVar3 = (code *)swi(3);
    (*pcVar3)();
    return;
  }
  func_0x00018064beb0(*param_1,param_1[1],lVar6);
  lVar1 = *param_1;
  lVar2 = param_1[1];
  lVar4 = lVar1;
  if (lVar1 != 0) {
    for (; lVar4 != lVar2; lVar4 = lVar4 + 0x10) {
      if (*(int *)(lVar4 + 8) != 0) {
        _terminate__YAXXZ();
        pcVar3 = (code *)swi(3);
        (*pcVar3)();
        return;
      }
    }
    __3_YAXPEAX_Z(lVar1);
  }
  *param_1 = lVar6;
  param_1[1] = (lVar2 - lVar1 & 0xfffffffffffffff0U) + lVar6;
  param_1[2] = uVar5 * 0x10 + lVar6;
  return;
}

