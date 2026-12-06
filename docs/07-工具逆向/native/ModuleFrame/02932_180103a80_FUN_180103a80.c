
void FUN_180103a80(longlong param_1,undefined8 param_2)

{
  longlong lVar1;
  
  if (*(longlong **)(param_1 + 0x38) != (longlong *)0x0) {
    lVar1 = (**(code **)(**(longlong **)(param_1 + 0x38) + 0x18))();
    if (lVar1 != 0) {
      FUN_180101fb0(*(longlong *)(param_1 + 0x38) + 0x18,param_2);
      return;
    }
  }
  lVar1 = FUN_180106460(*(longlong *)(param_1 + 8),*(longlong *)(param_1 + 8) + 0x208);
  FUN_180101fb0(lVar1 + 0x18,param_2);
  if (*(longlong *)(lVar1 + 8) == *(longlong *)(param_1 + 8)) {
    FUN_180103050(*(longlong *)(param_1 + 8),lVar1);
    if (*(longlong *)(param_1 + 0x38) == 0) {
      *(longlong *)(param_1 + 0x40) = lVar1;
      *(longlong *)(param_1 + 0x38) = lVar1;
      *(undefined8 *)(lVar1 + 0x50) = 0;
    }
    else {
      *(longlong *)(*(longlong *)(param_1 + 0x38) + 0x48) = lVar1;
      *(undefined8 *)(lVar1 + 0x50) = *(undefined8 *)(param_1 + 0x38);
      *(longlong *)(param_1 + 0x38) = lVar1;
    }
    *(undefined8 *)(lVar1 + 0x48) = 0;
    *(longlong *)(lVar1 + 0x10) = param_1;
  }
  return;
}

