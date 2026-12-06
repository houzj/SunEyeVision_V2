
undefined1 FUN_180184cf0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined1 uVar1;
  void *local_20;
  undefined8 uStack_18;
  undefined8 local_10;
  
  local_20 = (void *)0x0;
  uStack_18 = 0;
  local_10 = 0;
  FUN_180184840(0,&local_20,param_3,param_4,0xfffffffffffffffe);
  uVar1 = FUN_180184dd0(*(undefined8 *)(*(longlong *)(param_1 + 0x18) + 0x10),&local_20,param_2);
  if (local_20 != (void *)0x0) {
    operator_delete(local_20);
  }
  return uVar1;
}

