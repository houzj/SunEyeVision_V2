
void FUN_1805a99b0(longlong *param_1)

{
  longlong lVar1;
  longlong lVar2;
  code *pcVar3;
  ulonglong uVar4;
  longlong lVar5;
  ulonglong uVar6;
  
  if (param_1[2] - param_1[1] >> 3 != 0) {
    return;
  }
  lVar5 = param_1[1] - *param_1 >> 3;
  if (lVar5 != 0x1fffffffffffffff) {
    uVar6 = lVar5 + 1;
    uVar4 = param_1[2] - *param_1 >> 3;
    if (0x1fffffffffffffff - (uVar4 >> 1) < uVar4) {
      uVar4 = 0;
      if (uVar6 != 0) {
        uVar4 = uVar6;
      }
    }
    else {
      uVar4 = uVar4 + (uVar4 >> 1);
      if (uVar4 < uVar6) {
        uVar4 = uVar6;
      }
    }
    lVar5 = 0;
    if ((uVar4 != 0) &&
       ((0x1fffffffffffffff < uVar4 || (lVar5 = __2_YAPEAX_K_Z(uVar4 * 8), lVar5 == 0)))) {
      __Xbad_alloc_std__YAXXZ();
      pcVar3 = (code *)swi(3);
      (*pcVar3)();
      return;
    }
    memmove(lVar5,*param_1,param_1[1] - *param_1 & 0xfffffffffffffff8);
    lVar1 = *param_1;
    lVar2 = param_1[1];
    if (lVar1 != 0) {
      __3_YAXPEAX_Z();
    }
    *param_1 = lVar5;
    param_1[2] = lVar5 + uVar4 * 8;
    param_1[1] = lVar5 + (lVar2 - lVar1 >> 3) * 8;
    return;
  }
  __Xlength_error_std__YAXPEBD_Z(&UNK_1807c9fb0);
  pcVar3 = (code *)swi(3);
  (*pcVar3)();
  return;
}

