
void FUN_180147360(longlong param_1)

{
  longlong lVar1;
  
  if (*(longlong *)(param_1 + 8) != 0) {
    lVar1 = *(longlong *)(*(longlong *)(*(longlong *)(param_1 + 8) + 0x60) + 8);
    FUN_18014fae0(lVar1 + 0x1c8);
    *(undefined4 *)(lVar1 + 0x2c0) = 9;
    if (*(longlong *)(lVar1 + 0x2c8) != 0) {
      (**(code **)(lVar1 + 0x2c8))
                (2,*(undefined8 *)(lVar1 + 0x268),0,*(undefined4 *)(lVar1 + 0x2c0));
    }
  }
  return;
}

