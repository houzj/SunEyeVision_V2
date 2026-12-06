
void FUN_1805fda50(uint *param_1,undefined8 param_2,uint param_3,undefined8 param_4)

{
  ulonglong uVar1;
  
  *(undefined2 *)((longlong)param_1 + 0xe) = 4;
  if (param_3 == 0) {
    *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) & 0xffff000000000000;
  }
  else {
    uVar1 = FUN_1805fdc00(param_4,(ulonglong)param_3 << 4);
    *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) & 0xffff000000000000;
    *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) | uVar1;
    func_0x000180746604(uVar1,param_2,(ulonglong)param_3 << 4);
  }
  *param_1 = param_3;
  param_1[1] = param_3;
  return;
}

