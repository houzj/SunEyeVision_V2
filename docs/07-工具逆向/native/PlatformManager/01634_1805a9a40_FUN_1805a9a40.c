
void FUN_1805a9a40(longlong *param_1,ulonglong param_2)

{
  longlong lVar1;
  longlong lVar2;
  code *pcVar3;
  longlong lVar4;
  
  lVar4 = 0;
  if (param_2 != 0) {
    if (param_2 < 0x2000000000000000) {
      lVar4 = __2_YAPEAX_K_Z(param_2 * 8);
      if (lVar4 != 0) goto code_r0x0001805a9a88;
    }
    __Xbad_alloc_std__YAXXZ();
    pcVar3 = (code *)swi(3);
    (*pcVar3)();
    return;
  }
code_r0x0001805a9a88:
  memmove(lVar4,*param_1,param_1[1] - *param_1 & 0xfffffffffffffff8);
  lVar1 = *param_1;
  lVar2 = param_1[1];
  if (lVar1 != 0) {
    __3_YAXPEAX_Z();
  }
  *param_1 = lVar4;
  param_1[2] = lVar4 + param_2 * 8;
  param_1[1] = lVar4 + (lVar2 - lVar1 >> 3) * 8;
  return;
}

