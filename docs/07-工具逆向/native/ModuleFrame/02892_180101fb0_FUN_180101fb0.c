
void FUN_180101fb0(uint *param_1,void *param_2)

{
  void *_Dst;
  longlong lVar1;
  longlong lVar2;
  
  if ((*param_1 & 0x200) != 0) {
    operator_delete__(*(void **)(param_1 + 2));
  }
  *param_1 = 0;
  param_1[2] = 0;
  param_1[3] = 0;
  param_1[4] = 0;
  param_1[5] = 0;
  lVar1 = -1;
  do {
    lVar2 = lVar1;
    lVar1 = lVar2 + 1;
  } while (*(char *)(lVar1 + (longlong)param_2) != '\0');
  _Dst = operator_new(lVar2 + 2);
  *(void **)(param_1 + 2) = _Dst;
  memcpy(_Dst,param_2,lVar2 + 2);
  *param_1 = 0x200;
  *(longlong *)(param_1 + 4) = *(longlong *)(param_1 + 2) + lVar1;
  return;
}

