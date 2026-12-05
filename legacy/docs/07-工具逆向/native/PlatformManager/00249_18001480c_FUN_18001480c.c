
longlong FUN_18001480c(longlong param_1,undefined8 param_2)

{
  uint uVar1;
  longlong lVar2;
  longlong lVar3;
  
  lVar2 = func_0x000180014748(param_2);
  uVar1 = func_0x000180014760(lVar2);
  lVar3 = lVar2 + (ulonglong)uVar1;
  FUN_180014878(param_1,lVar2);
  uVar1 = func_0x000180014760(lVar3);
  *(longlong *)(param_1 + 0x10) = lVar3;
  return ((ulonglong)uVar1 + lVar3) - lVar2;
}

