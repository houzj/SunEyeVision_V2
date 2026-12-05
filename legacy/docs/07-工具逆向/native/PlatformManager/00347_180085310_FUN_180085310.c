
undefined8 FUN_180085310(longlong param_1,undefined8 param_2,undefined8 param_3,int param_4)

{
  int iVar1;
  
  iVar1 = FUN_180085164();
  FUN_180085240(param_1,iVar1,param_4);
  if (0 < param_4) {
    func_0x000180746604((ulonglong)*(uint *)(param_1 + 4 + (longlong)iVar1 * 0xc) + param_1,param_3,
                        (longlong)param_4);
  }
  return 0;
}

