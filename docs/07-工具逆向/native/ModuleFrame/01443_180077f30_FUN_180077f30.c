
void FUN_180077f30(uint *param_1,void *param_2,uint param_3,undefined8 param_4)

{
  void *_Dst;
  
  *(undefined2 *)((longlong)param_1 + 0xe) = 4;
  if (param_3 == 0) {
    *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) & 0xffff000000000000;
  }
  else {
    _Dst = (void *)FUN_1800780e0(param_4,(ulonglong)param_3 << 4);
    *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) & 0xffff000000000000;
    *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) | (ulonglong)_Dst;
    memcpy(_Dst,param_2,(ulonglong)param_3 << 4);
  }
  *param_1 = param_3;
  param_1[1] = param_3;
  return;
}

