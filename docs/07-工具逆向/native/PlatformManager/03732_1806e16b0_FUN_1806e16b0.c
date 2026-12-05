
void FUN_1806e16b0(longlong *param_1,ulonglong param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  lVar3 = 0;
  if (param_2 != 0) {
    if (param_2 < 0x4000000000000000) {
      lVar3 = func_0x000180745d1e(param_2 * 4);
      if (lVar3 != 0) goto code_r0x0001806e1710;
    }
    __Xbad_alloc_std__YAXXZ();
  }
code_r0x0001806e1710:
  memmove(lVar3,*param_1,(param_1[1] - *param_1 >> 2) * 4,param_4,uVar4);
  lVar1 = *param_1;
  lVar2 = param_1[1];
  if (lVar1 != 0) {
    func_0x000180745cac();
  }
  param_1[2] = lVar3 + param_2 * 4;
  param_1[1] = lVar3 + (lVar2 - lVar1 >> 2) * 4;
  *param_1 = lVar3;
  return;
}

