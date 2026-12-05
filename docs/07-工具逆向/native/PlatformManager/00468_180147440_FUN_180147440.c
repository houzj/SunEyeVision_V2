
void FUN_180147440(longlong *param_1,int param_2)

{
  longlong lVar1;
  longlong lVar2;
  
  lVar1 = *param_1;
  lVar2 = *(longlong *)(param_1[0xc] + 8);
  if (lVar1 != 0) {
    FUN_18014fae0(lVar1);
    *(undefined8 *)(lVar1 + 8) = 0;
  }
  if (*(int *)(lVar2 + 0x2c0) == 0) {
    *(uint *)(lVar2 + 0x2c0) = (uint)(param_2 != 0);
  }
  if (*(longlong *)(lVar2 + 0x2c8) != 0) {
    (**(code **)(lVar2 + 0x2c8))(2,*(undefined8 *)(lVar2 + 0x268),0,*(undefined4 *)(lVar2 + 0x2c0));
  }
  func_0x00018074608e(param_1);
  return;
}

