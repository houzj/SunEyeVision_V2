
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18000296c(longlong param_1,int param_2)

{
  int iVar1;
  undefined1 auStack_148 [32];
  undefined1 uStack_128;
  undefined1 auStack_127 [271];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_148;
  uStack_128 = 0;
  func_0x000180746610(auStack_127,0,0x103);
  if ((((param_1 != 0) && (param_2 != 0)) &&
      (iVar1 = GetModuleFileNameA(0,&uStack_128,0x104), iVar1 != 0)) && (iVar1 <= param_2)) {
    func_0x0001807466a6(param_1,&uStack_128);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_148);
  return;
}

