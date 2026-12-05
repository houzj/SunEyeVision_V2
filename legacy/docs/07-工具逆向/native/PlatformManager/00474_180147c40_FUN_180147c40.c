
void FUN_180147c40(longlong param_1,undefined4 param_2)

{
  int iVar1;
  int aiStack_48 [2];
  longlong lStack_40;
  undefined8 uStack_38;
  undefined1 auStack_30 [8];
  undefined8 uStack_28;
  undefined8 uStack_20;
  undefined8 uStack_18;
  longlong lStack_10;
  undefined4 uStack_4;
  
  uStack_18 = **(undefined8 **)(param_1 + 0x10);
  lStack_10 = param_1;
  uStack_4 = param_2;
  while (iVar1 = FUN_180145e1c(uStack_18,aiStack_48), iVar1 == 0) {
    if (aiStack_48[0] == 1) {
      iVar1 = FUN_18014d494(uStack_38,lStack_40,auStack_30,1,uStack_20);
      if (iVar1 != 0) {
        func_0x00018074608e(uStack_38);
      }
      func_0x00018074608e(uStack_28);
    }
    else if (aiStack_48[0] == 2) {
      FUN_180149de4(lStack_40,uStack_38);
    }
    else if (aiStack_48[0] == 3) {
      func_0x00018014d458(lStack_40);
      *(undefined4 *)(*(longlong *)(lStack_40 + 8) + 0x2c0) = 0xffffffff;
      FUN_180149de4(lStack_10,0);
    }
  }
  return;
}

