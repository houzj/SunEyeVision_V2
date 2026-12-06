
void FUN_180146bb0(longlong param_1)

{
  longlong lVar1;
  
  lVar1 = *(longlong *)(*(longlong *)(*(longlong *)(param_1 + 8) + 0x58) + 8);
  FUN_18014fae0(lVar1 + 0x1c8);
  *(undefined4 *)(lVar1 + 0x2c0) = 9;
  if (*(longlong *)(lVar1 + 0x2c8) != 0) {
    (**(code **)(lVar1 + 0x2c8))(4,*(undefined8 *)(lVar1 + 0x268),0,*(undefined4 *)(lVar1 + 0x2c0));
  }
  return;
}

