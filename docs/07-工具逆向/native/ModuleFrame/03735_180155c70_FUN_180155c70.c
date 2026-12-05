
void FUN_180155c70(longlong param_1,longlong *param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined1 local_38 [8];
  undefined8 local_30;
  longlong local_28;
  longlong local_20;
  
  if (*(longlong *)(param_1 + 8) == 0) {
    local_20 = *param_2;
    if (local_20 == 0) {
      return;
    }
    local_28 = param_2[1] + local_20;
    local_30 = param_4;
  }
  else {
    FUN_180158cf0(local_38,param_2[1],(longlong *)(param_1 + 8),param_4,0xfffffffffffffffe);
    lVar1 = *param_2;
    if (lVar1 != 0) {
      FUN_180159fb0(param_4,lVar1,param_2[1] + lVar1);
    }
    if (local_28 == 0) {
      return;
    }
    if (local_20 == 0) {
      return;
    }
    local_28 = local_20 + local_28;
  }
  FUN_180159fb0(local_30,local_20,local_28);
  return;
}

