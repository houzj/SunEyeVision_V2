
void FUN_180078050(undefined4 *param_1,undefined8 *param_2,undefined8 param_3)

{
  undefined4 *_Dst;
  
  if (*(uint *)(param_2 + 1) < 0xe) {
    *(undefined2 *)((longlong)param_1 + 0xe) = 0x1c05;
    *(char *)((longlong)param_1 + 0xd) = '\r' - *(char *)(param_2 + 1);
    _Dst = param_1;
  }
  else {
    *(undefined2 *)((longlong)param_1 + 0xe) = 0xc05;
    *param_1 = *(undefined4 *)(param_2 + 1);
    _Dst = (undefined4 *)FUN_1800780e0(param_3,*(int *)(param_2 + 1) + 1);
    *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) & 0xffff000000000000;
    *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) | (ulonglong)_Dst;
  }
  memcpy(_Dst,(void *)*param_2,(ulonglong)*(uint *)(param_2 + 1));
  *(undefined1 *)((ulonglong)*(uint *)(param_2 + 1) + (longlong)_Dst) = 0;
  return;
}

