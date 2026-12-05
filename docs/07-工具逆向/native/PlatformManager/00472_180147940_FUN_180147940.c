
void FUN_180147940(longlong param_1)

{
  longlong lVar1;
  longlong lVar2;
  
  lVar1 = *(longlong *)(param_1 + 8);
  lVar2 = *(longlong *)(lVar1 + 0x10);
  FUN_18014fae0(lVar2 + 0x1c8);
  func_0x00018014d458(lVar2 + 8);
  *(undefined4 *)(lVar2 + 0x2c0) = 9;
  if (*(longlong *)(lVar2 + 0x2c8) != 0) {
    (**(code **)(lVar2 + 0x2c8))(3,lVar1,0,*(undefined4 *)(lVar2 + 0x2c0));
  }
  return;
}

