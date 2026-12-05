
void FUN_180146840(longlong param_1,int param_2)

{
  longlong lVar1;
  
  lVar1 = *(longlong *)(param_1 + 8);
  *(uint *)(lVar1 + 0x2c0) = (uint)(param_2 != 0);
  (**(code **)(lVar1 + 0x2c8))(1,*(undefined8 *)(lVar1 + 0x268),0,*(undefined4 *)(lVar1 + 0x2c0));
  return;
}

