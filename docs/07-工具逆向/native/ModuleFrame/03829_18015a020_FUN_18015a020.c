
void FUN_18015a020(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  
  if (*(ulonglong *)(param_1 + 0x30) < 0x10) {
    lVar1 = param_1 + 0x18;
  }
  else {
    lVar1 = *(longlong *)(param_1 + 0x18);
  }
  if (lVar1 != 0) {
    FUN_180159fb0(param_4,lVar1,lVar1 + *(longlong *)(param_1 + 0x28));
    return;
  }
  return;
}

