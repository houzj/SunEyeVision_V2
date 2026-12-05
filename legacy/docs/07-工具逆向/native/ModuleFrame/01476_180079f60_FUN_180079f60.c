
int FUN_180079f60(undefined8 param_1,undefined8 param_2)

{
  int iVar1;
  void *pvVar2;
  uint uVar3;
  __uint64 _Var5;
  int local_res20 [2];
  int local_48 [2];
  void *local_40;
  undefined8 local_38;
  void *pvVar4;
  
  local_38 = 0xfffffffffffffffe;
  pvVar2 = (void *)0x0;
  _Var5 = 0x400;
  local_40 = (void *)0x0;
  local_res20[0] = 0;
  local_48[0] = 0;
  pvVar4 = pvVar2;
  do {
    if (pvVar2 == (void *)0x0) {
      pvVar2 = operator_new((longlong)(int)_Var5);
      local_40 = pvVar2;
    }
    iVar1 = FUN_18007a2b0(param_1,param_2,pvVar4,pvVar2,(int)_Var5,local_res20,local_48);
    if (iVar1 == -0x1fffffee) {
      if (pvVar2 != (void *)0x0) {
        operator_delete__(pvVar2);
        local_40 = (void *)0x0;
      }
      iVar1 = local_res20[0];
      _Var5 = (__uint64)local_res20[0];
      pvVar2 = operator_new(_Var5);
      local_40 = pvVar2;
      iVar1 = FUN_18007a2b0(param_1,param_2,pvVar4,pvVar2,iVar1,local_res20,local_48);
    }
  } while (((iVar1 == 0) && (iVar1 = FUN_18007be80(param_1,param_2,pvVar4,pvVar2), iVar1 == 0)) &&
          (uVar3 = (int)pvVar4 + 1, pvVar4 = (void *)(ulonglong)uVar3, (int)uVar3 < local_48[0]));
  if (pvVar2 != (void *)0x0) {
    operator_delete__(pvVar2);
  }
  return iVar1;
}

