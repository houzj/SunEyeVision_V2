
void FUN_1806489f0(longlong *param_1,ulonglong param_2)

{
  longlong lVar1;
  longlong lVar2;
  code *pcVar3;
  longlong lVar4;
  longlong lVar5;
  
  lVar5 = 0;
  if ((param_2 != 0) &&
     ((0xfffffffffffffff < param_2 || (lVar5 = __2_YAPEAX_K_Z(param_2 << 4), lVar5 == 0)))) {
    __Xbad_alloc_std__YAXXZ();
    pcVar3 = (code *)swi(3);
    (*pcVar3)();
    return;
  }
  func_0x00018064beb0(*param_1,param_1[1],lVar5);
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
  *param_1 = lVar5;
  param_1[1] = (lVar2 - lVar1 & 0xfffffffffffffff0U) + lVar5;
  param_1[2] = param_2 * 0x10 + lVar5;
  return;
}

